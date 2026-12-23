using System.Net;
using System.Security.Claims;
using System.Threading.RateLimiting;
using LRentACar.Infrastructure;
using LRentACar.Web.Components;
using LRentACar.Web.Presentation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

var migrateOnly = args.Contains("--migrate", StringComparer.Ordinal);
var seedCatalogue = args.Contains("--seed-catalogue", StringComparer.Ordinal);
var seedExplore = args.Contains("--seed-explore", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(argument => argument is not ("--migrate" or "--seed-catalogue" or "--seed-explore")).ToArray());
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
// Hosting request diagnostics contain full URLs; never record private rental bearer links.
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
builder.Services.AddRentalInfrastructure(builder.Configuration, builder.Environment.ContentRootPath);
builder.Services.AddCustomerDocuments();
builder.Services.AddRentalEvidence();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddPublicLocalization();
builder.Services.AddPublicSeo();
builder.Services.AddRentalPublicAccessSecurity();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<RentalDraftStore>();
builder.Services.AddScoped<RateCalculatorState>();
builder.Services.AddHttpClient<LocationMap>(client => client.Timeout = TimeSpan.FromSeconds(5))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/admin/iniciar-sesion";
    options.AccessDeniedPath = "/admin/iniciar-sesion";
    options.Cookie.Name = "LRentACar.Admin";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
var knownProxies = builder.Configuration.GetSection("Proxy:KnownProxies").Get<string[]>() ?? [];
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    foreach (var proxy in knownProxies.Where(value => !string.IsNullOrWhiteSpace(value)))
    {
        if (!IPAddress.TryParse(proxy, out var ip)) throw new InvalidOperationException("Proxy:KnownProxies debe contener direcciones IP válidas.");
        options.KnownProxies.Add(ip);
    }
    if (knownProxies.Any(value => !string.IsNullOrWhiteSpace(value)))
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync();
    if (seedCatalogue)
    {
        var manifestPath = Path.Combine(app.Environment.ContentRootPath, "Seed", "catalogue.json");
        var result = await scope.ServiceProvider.GetRequiredService<CatalogSeedImporter>().ImportAsync(manifestPath);
        app.Logger.LogInformation("Semilla completada: {Created} vehículos creados, {Completed} completados, {Skipped} omitidos y {Uploaded} fotos cargadas.",
            result.CreatedVehicles, result.CompletedVehicles, result.SkippedVehicles, result.UploadedPhotos);
    }
    if (seedExplore)
    {
        var manifestPath = Path.Combine(app.Environment.ContentRootPath, "Seed", "explore.json");
        var result = await scope.ServiceProvider.GetRequiredService<ExploreSeedImporter>().ImportAsync(manifestPath);
        app.Logger.LogInformation("Explorar: {Created} lugares creados, {Completed} completados, {Skipped} omitidos y {Uploaded} fotos cargadas.",
            result.CreatedPlaces, result.CompletedPlaces, result.SkippedPlaces, result.UploadedPhotos);
    }
}
if (migrateOnly || seedCatalogue || seedExplore)
{
    app.Logger.LogInformation("Migraciones y configuración inicial de rentacar completadas.");
    await app.DisposeAsync();
    return;
}
app.UseForwardedHeaders();
app.UseRentalPublicAccessSecurity();
app.UsePublicLocalization();
app.UsePublicSeo();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    if (context.Request.Path.StartsWithSegments("/admin") || context.Request.Path.StartsWithSegments("/auth")
        || context.Request.Path.Value?.EndsWith("/reservar", StringComparison.OrdinalIgnoreCase) == true)
    {
        context.Response.Headers.CacheControl = "no-cache, no-store";
        context.Response.Headers.Pragma = "no-cache";
    }
    await next();
});
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapPublicSeo();
app.MapPost("/auth/login", async (HttpContext context, IAntiforgery antiforgery, AdminAuthenticationService authentication) =>
{
    try { await antiforgery.ValidateRequestAsync(context); }
    catch (AntiforgeryValidationException) { return Results.BadRequest("La sesión del formulario venció. Recarga la página e intenta de nuevo."); }
    var form = await context.Request.ReadFormAsync();
    var user = await authentication.AuthenticateAsync(form["email"], form["password"], context.RequestAborted);
    if (user is null) return Results.LocalRedirect("/admin/iniciar-sesion?error=credentials");
    var identity = new ClaimsIdentity([
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Email), new Claim(ClaimTypes.Role, "Administrator")
    ], CookieAuthenticationDefaults.AuthenticationScheme);
    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    return Results.LocalRedirect("/admin");
}).RequireRateLimiting("login");
app.MapPost("/auth/logout", async (HttpContext context, IAntiforgery antiforgery) =>
{
    try { await antiforgery.ValidateRequestAsync(context); }
    catch (AntiforgeryValidationException) { return Results.BadRequest(); }
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect("/admin/iniciar-sesion");
}).RequireAuthorization();
app.MapCustomerDocuments();
app.MapRentalEvidence();
app.MapRentalDocuments();
app.MapRentalPublicImages();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

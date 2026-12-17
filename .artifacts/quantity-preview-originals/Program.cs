using System.Net;
using LRentACar.Core;
using LRentACar.Infrastructure;
using LRentACar.Web.Components;
using LRentACar.Web.Presentation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using VisualPreview;

// Local visual review host. Never calls the production entry point or Infrastructure registration.
var workspace = FindWorkspace();
var previewDirectory = Path.Combine(workspace, ".tools", "visual-preview");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = [],
    ContentRootPath = previewDirectory,
    WebRootPath = Path.Combine(previewDirectory, "wwwroot"),
    EnvironmentName = Environments.Development
});
// No connection strings, user secrets, AWS settings or production appsettings are loaded into this host.
builder.Configuration.Sources.Clear();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Warning);
var previewPort = int.TryParse(Environment.GetEnvironmentVariable("VISUAL_PREVIEW_PORT"), out var requestedPort) ? requestedPort : 5203;
builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, previewPort));
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddPublicLocalization();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<RentalDraftStore>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication("LocalVisualPreview")
    .AddScheme<AuthenticationSchemeOptions, LocalPreviewAuthenticationHandler>("LocalVisualPreview", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddSingleton(new PreviewCatalog(workspace));
builder.Services.AddSingleton<ICatalogService>(services => services.GetRequiredService<PreviewCatalog>());
builder.Services.AddSingleton<IAdminCatalogService>(services => services.GetRequiredService<PreviewCatalog>());
builder.Services.AddSingleton<PreviewReservationService>();
builder.Services.AddSingleton<IReservationService>(services => services.GetRequiredService<PreviewReservationService>());
builder.Services.AddSingleton<IAdminReservationService>(services => services.GetRequiredService<PreviewReservationService>());
builder.Services.AddSingleton<PreviewRentalManagement>();
builder.Services.AddSingleton<ICustomerService>(services => services.GetRequiredService<PreviewRentalManagement>());
builder.Services.AddSingleton<IAdminRentalService>(services => services.GetRequiredService<PreviewRentalManagement>());
builder.Services.AddSingleton<ICustomerDocumentService>(services => services.GetRequiredService<PreviewRentalManagement>());
builder.Services.AddSingleton<AdminAuthenticationService>();
builder.Services.AddSingleton<ImageStorageService>();

var app = builder.Build();
var reservationExamples = Environment.GetEnvironmentVariable("VISUAL_PREVIEW_ADMIN_RESERVATIONS");
if (reservationExamples is "examples" or "paging")
    await app.Services.GetRequiredService<PreviewReservationService>().SeedExamplesAsync(reservationExamples == "paging" ? 27 : 3);
else if (reservationExamples == "payments")
    await app.Services.GetRequiredService<PreviewReservationService>().SeedPaymentExamplesAsync();
else if (reservationExamples == "statuses")
{
    var reservations = app.Services.GetRequiredService<PreviewReservationService>();
    var rentals = app.Services.GetRequiredService<PreviewRentalManagement>();
    await reservations.SeedExamplesAsync(6);
    await reservations.MarkReviewedAsync(2);
    await reservations.CancelReservationAsync(4);
    foreach (var requestId in new long[] { 3, 5, 6 })
    {
        var request = (await reservations.GetReservationAsync(requestId))!;
        var quote = request.Quote;
        var rentalId = await rentals.CreateRentalAsync(new RentalSubmission(Guid.NewGuid(),
            Guid.Parse("11111111-1111-4111-8111-111111111111"), requestId, new ReservationSelection(),
            quote.UnitPrice, quote.Total, quote.DepositUsd, quote.InsuranceIncluded, "VISTA PREVIA: estados y acciones."));
        if (requestId != 3)
        {
            var rental = (await rentals.GetRentalAsync(rentalId))!;
            await rentals.ChangeStatusAsync(rentalId, requestId == 5 ? RentalStatuses.Completed : RentalStatuses.Cancelled, rental.RowVersion);
        }
    }
}
app.UsePublicLocalization();
app.Use(async (context, next) =>
{
    var address = context.Connection.RemoteIpAddress;
    if (address is null || !IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
    context.Response.Headers["X-Visual-Preview"] = "seed-snapshot-memory-only-no-database";
    // Deliberately no login/logout endpoint: no production credentials or cookie are used.
    if (context.Request.Path.StartsWithSegments("/auth"))
    {
        context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
        return;
    }
    await next();
});
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/__visual-preview", () => Results.Text(
    "VISTA PREVIA LOCAL: Razor real enlazado, semilla de 9 vehículos y cambios solo en memoria. " +
    "Sin SQL, migraciones, AWS ni cuenta real. No valida login, seguridad o persistencia. " +
    "La selección usa En local y departamentos/regiones; no representa sucursales ni cobertura confirmada. WhatsApp es simulado; guardar vuelve a esta página sin contactar terceros. " +
    "Reiniciar descarta cambios. ?previewAnonymous=1 omite identidad local; ?previewHasAdmin=0 muestra acceso sin configurar."));
app.MapGet("/__visual-reservations", (PreviewReservationService reservations) => Results.Json(reservations.Snapshot()));
app.MapGet("/__visual-rentals", (PreviewRentalManagement rentals) => Results.Json(rentals.Snapshot()));
app.MapCustomerDocuments();
app.MapGet("/robots.txt", () => Results.Text("User-agent: *\nDisallow: /\n", "text/plain"));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Logger.LogWarning("VISTA PREVIA LOCAL http://127.0.0.1:{Port} — datos de semilla; cambios SOLO en memoria; sin SQL/AWS ni login real.", previewPort);
app.Run();

static string FindWorkspace()
{
    for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory()); directory is not null; directory = directory.Parent)
        if (File.Exists(Path.Combine(directory.FullName, "Agent.md")) && Directory.Exists(Path.Combine(directory.FullName, "src")))
            return directory.FullName;
    throw new InvalidOperationException("Ejecuta la vista previa desde la raíz del repositorio.");
}

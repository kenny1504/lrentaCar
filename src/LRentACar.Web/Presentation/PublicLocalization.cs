using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace LRentACar.Web.Presentation;

public static class PublicLocalization
{
    public static IServiceCollection AddPublicLocalization(this IServiceCollection services)
    {
        services.AddLocalization();
        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.SetDefaultCulture("es-NI").AddSupportedCultures("es-NI", "en-US")
                .AddSupportedUICultures("es-NI", "en-US");
            options.ApplyCurrentCultureToResponseHeaders = true;
            options.RequestCultureProviders.Insert(0, new CustomRequestCultureProvider(context =>
            {
                var culture = Normalize(context.Request.Query["lang"].ToString());
                return Task.FromResult(culture is null ? null : new ProviderCultureResult(culture));
            }));
        });
        return services;
    }

    public static IApplicationBuilder UsePublicLocalization(this IApplicationBuilder app)
    {
        app.UseRequestLocalization();
        return app.Use(async (context, next) =>
        {
            // Persist the resolved language before SSR starts, including the first visit.
            // The cookie also supplies the culture to subsequent Blazor server connections.
            var culture = CultureInfo.CurrentUICulture.Name;
            var cookie = CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture));
            if (context.Request.Cookies[CookieRequestCultureProvider.DefaultCookieName] != cookie)
                context.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, cookie, new CookieOptions
                {
                    Path = context.Request.PathBase.HasValue ? context.Request.PathBase.Value : "/",
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = context.Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    IsEssential = true
                });
            context.Response.Headers.ContentLanguage = culture;
            // Language may come from the persisted preference or the browser on URLs without lang.
            context.Response.Headers.AppendCommaSeparatedValues("Vary", "Accept-Language", "Cookie");
            await next();
        });
    }

    private static string? Normalize(string language) => language.ToLowerInvariant() switch
    {
        "es" or "es-ni" => "es-NI",
        "en" or "en-us" => "en-US",
        _ => null
    };
}

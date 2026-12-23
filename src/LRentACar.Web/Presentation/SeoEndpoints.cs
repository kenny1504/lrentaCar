using System.Globalization;
using System.Text;
using System.Xml.Linq;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class SeoEndpoints
{
    public static IServiceCollection AddPublicSeo(this IServiceCollection services) => services.AddSingleton<SeoSettings>();

    public static IApplicationBuilder UsePublicSeo(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            var seo = context.RequestServices.GetRequiredService<SeoSettings>();
            var path = context.Request.Path;
            context.Response.OnStarting(() =>
            {
                if (!seo.CanIndex || context.Response.StatusCode >= 400
                    || path.StartsWithSegments("/admin") || path.StartsWithSegments("/auth")
                    || path.StartsWithSegments("/contratacion")
                    || path.StartsWithSegments("/_blazor") || path.StartsWithSegments("/health")
                    || path.StartsWithSegments("/error") || path.StartsWithSegments("/not-found")
                    || path.Value?.TrimEnd('/').EndsWith("/reservar", StringComparison.OrdinalIgnoreCase) == true)
                    context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
                return Task.CompletedTask;
            });
            await next(context);
        });
    }

    public static IEndpointRouteBuilder MapPublicSeo(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/robots.txt", (SeoSettings seo) => Results.Text(seo.CanIndex
            ? $"User-agent: *\nAllow: /\nDisallow: /contratacion\nSitemap: {new Uri(seo.PublicBaseUri!, "sitemap.xml").AbsoluteUri}\n"
            : "User-agent: *\nDisallow: /\n", "text/plain", Encoding.UTF8));

        endpoints.MapGet("/sitemap.xml", async (SeoSettings seo, ICatalogService catalog, IExploreService explore, CancellationToken ct) =>
        {
            if (!seo.CanIndex) return Results.NotFound();
            var vehiclesTask = catalog.GetVehiclesAsync(ct: ct);
            var placesTask = explore.GetPlacesAsync(ct: ct);
            await Task.WhenAll(vehiclesTask, placesTask);
            var vehicles = await vehiclesTask;
            var places = await placesTask;
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            var entries = new List<XElement>();
            Add("/");
            Add("/vehiculos");
            // Match the public catalogue's page size; each page has its own canonical URL.
            for (var page = 2; page <= (vehicles.Count + CatalogPagination.PageSize - 1) / CatalogPagination.PageSize; page++)
                Add("/vehiculos", pageNumber: page);
            Add("/contacto");
            Add("/explorar");
            foreach (var vehicle in vehicles) Add($"/vehiculos/{Uri.EscapeDataString(vehicle.Slug)}");
            foreach (var place in places) Add($"/explorar/{Uri.EscapeDataString(place.Slug)}", place.UpdatedAtUtc);
            var document = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(ns + "urlset", entries));
            return Results.Text(document.Declaration + "\n" + document, "application/xml", Encoding.UTF8);

            void Add(string path, DateTime? modified = null, int pageNumber = 1)
            {
                foreach (var language in new[] { "es", "en" })
                {
                    var entry = new XElement(ns + "url", new XElement(ns + "loc", seo.PageUrl(path, language, pageNumber)));
                    if (modified is { } date && date != default)
                        entry.Add(new XElement(ns + "lastmod", DateTime.SpecifyKind(date, DateTimeKind.Utc).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture)));
                    entries.Add(entry);
                }
            }
        });
        return endpoints;
    }
}

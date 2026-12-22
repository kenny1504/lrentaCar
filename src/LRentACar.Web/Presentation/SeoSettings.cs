using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

public sealed class SeoSettings
{
    public Uri? PublicBaseUri { get; }
    public bool CanIndex { get; }
    public string GoogleSiteVerification { get; }
    public string BingSiteVerification { get; }

    public SeoSettings(IConfiguration configuration, IHostEnvironment environment)
    {
        var baseUrl = configuration["Seo:PublicBaseUrl"]?.Trim();
        if (!string.IsNullOrEmpty(baseUrl))
        {
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri)
                || uri.Scheme != Uri.UriSchemeHttps || uri.IsLoopback
                || !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query)
                || !string.IsNullOrEmpty(uri.Fragment) || uri.AbsolutePath != "/")
                throw new InvalidOperationException("Seo:PublicBaseUrl debe ser el origen HTTPS público, sin ruta, credenciales, parámetros ni fragmento.");
            PublicBaseUri = uri;
        }

        // Only Production with a configured public origin and indexing enabled advertises to crawlers.
        CanIndex = environment.IsProduction() && configuration.GetValue("Seo:IndexingEnabled", true)
            && PublicBaseUri is not null;
        GoogleSiteVerification = configuration["Seo:GoogleSiteVerification"]?.Trim() ?? "";
        BingSiteVerification = configuration["Seo:BingSiteVerification"]?.Trim() ?? "";
    }

    public string PageUrl(string path, string language, int pageNumber = 1, string? fallbackBaseUrl = null, bool useCurrentOrigin = false)
    {
        var root = useCurrentOrigin && fallbackBaseUrl is not null
            ? new Uri(fallbackBaseUrl) : PublicBaseUri ?? new Uri(fallbackBaseUrl ?? "http://localhost/");
        var url = new Uri(root, path.TrimStart('/')).AbsoluteUri;
        url = QueryHelpers.AddQueryString(url, "lang", language == "en" ? "en" : "es");
        return pageNumber > 1 ? QueryHelpers.AddQueryString(url, "page", pageNumber.ToString(System.Globalization.CultureInfo.InvariantCulture)) : url;
    }

    public string? ImageUrl(string? path, string? fallbackBaseUrl = null, bool useCurrentOrigin = false)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        var root = useCurrentOrigin && fallbackBaseUrl is not null
            ? new Uri(fallbackBaseUrl) : PublicBaseUri ?? new Uri(fallbackBaseUrl ?? "http://localhost/");
        return Uri.TryCreate(root, path, out var uri) && uri.Scheme is "http" or "https"
            && string.IsNullOrEmpty(uri.UserInfo) ? uri.AbsoluteUri : null;
    }
}

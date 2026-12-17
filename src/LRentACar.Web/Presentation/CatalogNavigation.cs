using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

/// <summary>Keeps the public catalogue context without accepting an external return destination.</summary>
public static class CatalogNavigation
{
    private static readonly HashSet<string> Parameters = new(StringComparer.OrdinalIgnoreCase)
        { "lang", "search", "category", "currency", "period", "min", "max", "sort", "page" };

    public static string FromCurrentPage(string uri) => ReturnUrl(new Uri(uri).PathAndQuery);

    public static string ReturnUrl(string? requested)
    {
        if (string.IsNullOrWhiteSpace(requested) || requested.Contains('\\') || !requested.StartsWith('/'))
            return DefaultUrl;

        var fragmentIndex = requested.IndexOf('#');
        var destination = fragmentIndex >= 0 ? requested[..fragmentIndex] : requested;
        var queryIndex = destination.IndexOf('?');
        var path = queryIndex >= 0 ? destination[..queryIndex] : destination;
        if (!string.Equals(path, "/vehiculos", StringComparison.Ordinal)) return DefaultUrl;

        var values = queryIndex >= 0
            ? QueryHelpers.ParseQuery(destination[queryIndex..])
                .Where(pair => Parameters.Contains(pair.Key))
                .ToDictionary(pair => pair.Key, pair => (string?)pair.Value.FirstOrDefault(), StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        values["lang"] = PublicText.Language;
        return QueryHelpers.AddQueryString("/vehiculos", values) + "#catalogo";
    }

    private static string DefaultUrl => QueryHelpers.AddQueryString("/vehiculos", "lang", PublicText.Language) + "#catalogo";
}

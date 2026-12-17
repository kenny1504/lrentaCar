using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;

namespace LRentACar.Web.Presentation;

public sealed class LocationMap(HttpClient client, IMemoryCache cache, ILogger<LocationMap> logger)
{
    private static readonly HashSet<string> AllowedHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "maps.app.goo.gl", "goo.gl", "google.com", "www.google.com", "maps.google.com"
    };
    private static readonly Regex PlaceToken = new(@"!1s(0x[0-9a-fA-F]+:0x[0-9a-fA-F]+)", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    private static readonly Regex Coordinates = new(@"!3d(-?\d+(?:\.\d+)?)!4d(-?\d+(?:\.\d+)?)", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);

    public async Task<string?> GetEmbedUrlAsync(string? mapUrl)
    {
        if (string.IsNullOrWhiteSpace(mapUrl) || mapUrl.Length > 2048
            || !Uri.TryCreate(mapUrl.Trim(), UriKind.Absolute, out var uri) || !IsAllowed(uri))
            return null;

        var cacheKey = $"location-map:{uri.AbsoluteUri}";
        if (cache.TryGetValue(cacheKey, out string? cached)) return cached;

        string? result = null;
        try { result = await ResolveAsync(uri); }
        catch (HttpRequestException) { logger.LogWarning("No se pudo resolver el enlace del mapa de una ubicación."); }
        catch (TaskCanceledException) { logger.LogWarning("La resolución del enlace del mapa de una ubicación excedió el tiempo disponible."); }

        cache.Set(cacheKey, result, result is null ? TimeSpan.FromMinutes(5) : TimeSpan.FromHours(6));
        return result;
    }

    private async Task<string?> ResolveAsync(Uri uri)
    {
        for (var redirects = 0; redirects <= 4; redirects++)
        {
            if (ToEmbedUrl(uri) is { } embed) return embed;

            using var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
            if ((int)response.StatusCode is not (301 or 302 or 303 or 307 or 308)
                || redirects == 4 || response.Headers.Location is not { } destination)
                return null;

            var next = destination.IsAbsoluteUri ? destination : new Uri(uri, destination);
            if (!IsAllowed(next)) return null;
            uri = next;
        }
        return null;
    }

    private static bool IsAllowed(Uri uri) => uri.Scheme == Uri.UriSchemeHttps && uri.Port == 443
        && string.IsNullOrEmpty(uri.UserInfo) && AllowedHosts.Contains(uri.IdnHost)
        && (uri.IdnHost != "goo.gl" || uri.AbsolutePath == "/maps"
            || uri.AbsolutePath.StartsWith("/maps/", StringComparison.Ordinal));

    private static string? ToEmbedUrl(Uri uri)
    {
        if (uri.IdnHost is "maps.app.goo.gl" or "goo.gl") return null;
        if (uri.AbsolutePath == "/maps/embed" || uri.AbsolutePath.StartsWith("/maps/embed/", StringComparison.Ordinal))
            return uri.AbsoluteUri;
        if (uri.IdnHost != "maps.google.com" && uri.AbsolutePath != "/maps"
            && !uri.AbsolutePath.StartsWith("/maps/", StringComparison.Ordinal)) return null;

        var query = QueryHelpers.ParseQuery(uri.Query);
        if (query.TryGetValue("cid", out var cid) && ulong.TryParse(cid.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var numericId))
            return Embed("cid", numericId.ToString(CultureInfo.InvariantCulture));
        if (query.TryGetValue("ftid", out var ftid) && Cid(ftid.ToString()) is { } featureId)
            return Embed("cid", featureId);

        var data = Uri.UnescapeDataString(uri.PathAndQuery);
        var place = PlaceToken.Match(data);
        if (place.Success && Cid(place.Groups[1].Value) is { } placeId)
            return Embed("cid", placeId);
        if (query.TryGetValue("query_place_id", out var queryPlaceId) && !string.IsNullOrWhiteSpace(queryPlaceId))
            return Embed("q", $"place_id:{queryPlaceId}");

        var coordinates = Coordinates.Match(data);
        if (coordinates.Success && ValidCoordinates(coordinates.Groups[1].Value, coordinates.Groups[2].Value))
            return Embed("q", $"{coordinates.Groups[1].Value},{coordinates.Groups[2].Value}");
        foreach (var key in new[] { "q", "query", "ll" })
        {
            if (query.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                if (key == "ll")
                {
                    var parts = value.ToString().Split(',');
                    if (parts.Length != 2 || !ValidCoordinates(parts[0], parts[1])) continue;
                }
                return Embed("q", value.ToString());
            }
        }
        return null;
    }

    private static string? Cid(string value)
    {
        var separator = value.LastIndexOf(':');
        var hex = value[(separator + 1)..];
        return hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && ulong.TryParse(hex.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var id)
            ? id.ToString(CultureInfo.InvariantCulture) : null;
    }

    private static bool ValidCoordinates(string latitude, string longitude) =>
        decimal.TryParse(latitude, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var lat)
        && decimal.TryParse(longitude, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var lon)
        && lat is >= -90 and <= 90 && lon is >= -180 and <= 180;

    private static string Embed(string key, string value) =>
        QueryHelpers.AddQueryString("https://www.google.com/maps", new Dictionary<string, string?> { [key] = value, ["output"] = "embed" });
}

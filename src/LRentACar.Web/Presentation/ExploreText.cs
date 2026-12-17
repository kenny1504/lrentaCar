using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class ExploreText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.ExploreText", typeof(ExploreText).Assembly);
    public static bool English => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";
    public static string Get(string key, params object?[] values)
    {
        var text = Resources.GetString(key == "EXPLORAR" ? "NavExplore" : key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, values);
    }
    public static string Content(string spanish, string english) => English && !string.IsNullOrWhiteSpace(english) ? english : spanish;
    public static string Title(ExplorePlace place) => Content(place.Title, place.TitleEn);
    public static string Region(ExplorePlace place) => Content(place.Region, place.RegionEn);
    public static string Summary(ExplorePlace place) => Content(place.Summary, place.SummaryEn);
    public static string Alt(ExplorePhoto photo) => Content(photo.AltText, photo.AltTextEn);
    public static IEnumerable<string> Paragraphs(string value) => value.Replace("\r", "").Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    public static IEnumerable<string> Lines(string value) => value.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    public static bool HasSpanishFallback(ExplorePlace place) => English && new[] { place.TitleEn, place.SummaryEn, place.BodyEn, place.ActivitiesEn }.Any(string.IsNullOrWhiteSpace);

    public static string Credit(ExplorePhoto photo)
    {
        var credit = Regex.Replace(photo.Attribution,
            @"https://(?:creativecommons\.org/[^\s]+|unsplash\.com/license/?|www\.pexels\.com/license/?)",
            "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        return string.Join(" · ", credit.Split('·', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(part => !part.Equals(photo.License, StringComparison.OrdinalIgnoreCase)));
    }

    public static string? LicenseUrl(ExplorePhoto photo)
    {
        foreach (Match match in Regex.Matches(photo.Attribution, @"https://creativecommons\.org/[^\s]+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
        {
            var candidate = match.Value.TrimEnd('.', ',', ';', ')', ']');
            if (Uri.TryCreate(candidate, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
                && uri.Host.Equals("creativecommons.org", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(uri.UserInfo)
                && (uri.AbsolutePath.StartsWith("/licenses/", StringComparison.Ordinal) || uri.AbsolutePath.StartsWith("/publicdomain/", StringComparison.Ordinal))) return uri.AbsoluteUri;
        }
        return photo.License.Trim().ToUpperInvariant() switch
        {
            "UNSPLASH LICENSE" => "https://unsplash.com/license",
            "PEXELS LICENSE" => "https://www.pexels.com/license/",
            "CC BY 2.0" => "https://creativecommons.org/licenses/by/2.0/",
            "CC BY 4.0" => "https://creativecommons.org/licenses/by/4.0/",
            "CC BY-SA 4.0" => "https://creativecommons.org/licenses/by-sa/4.0/",
            "CC0" or "CC0 1.0" => "https://creativecommons.org/publicdomain/zero/1.0/",
            _ => null
        };
    }
}

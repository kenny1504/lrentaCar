using System.Globalization;
using System.Resources;
using System.Text.Json;
using LRentACar.Core;
using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

/// <summary>Search metadata built only from the same published content shown on each page.</summary>
public static class SeoStructuredData
{
    private static readonly ResourceManager PublicResources = new("LRentACar.Web.Resources.PublicText", typeof(PublicText).Assembly);
    private static readonly ResourceManager ExploreResources = new("LRentACar.Web.Resources.ExploreText", typeof(ExploreText).Assembly);

    public static string Business(BusinessContent content, string rootUrl, string language)
    {
        var root = Root(rootUrl);
        var settings = content.Settings;
        var business = Organization(settings, root);
        business["@type"] = "AutoRental";
        business["url"] = Localized(root, "/", language);
        AddText(business, "telephone", settings.Phone);
        AddText(business, "email", settings.Email);

        var location = content.Locations.FirstOrDefault(item => item.IsPrimary) ?? content.Locations.FirstOrDefault();
        if (location is not null && !string.IsNullOrWhiteSpace(location.Address))
        {
            business["address"] = new Dictionary<string, object?>
            {
                ["@type"] = "PostalAddress",
                ["streetAddress"] = location.Address,
                ["addressCountry"] = "NI"
            };
        }

        var socialLinks = content.SocialLinks.Select(link => External(link.Url)).OfType<string>().Distinct().ToArray();
        if (socialLinks.Length > 0) business["sameAs"] = socialLinks;

        return Serialize(
            new Dictionary<string, object?>
            {
                ["@type"] = "WebSite",
                ["@id"] = root.AbsoluteUri + "#website",
                ["name"] = settings.Name,
                ["url"] = Localized(root, "/", language),
                ["inLanguage"] = new[] { "es", "en" },
                ["publisher"] = Reference(root.AbsoluteUri + "#business")
            },
            business);
    }

    public static string Vehicle(Vehicle vehicle, BusinessSettings settings, string pageUrl, string rootUrl, string language)
    {
        var root = Root(rootUrl);
        var car = new Dictionary<string, object?>
        {
            ["@type"] = "Car",
            ["@id"] = pageUrl + "#vehicle",
            ["name"] = vehicle.Name,
            ["url"] = pageUrl
        };
        if (!string.IsNullOrWhiteSpace(vehicle.Brand))
            car["brand"] = new Dictionary<string, object?> { ["@type"] = "Brand", ["name"] = vehicle.Brand };
        AddText(car, "model", vehicle.Model);
        AddText(car, "description", vehicle.Description);
        if (vehicle.Year is { } year) car["vehicleModelDate"] = year.ToString(CultureInfo.InvariantCulture);
        if (vehicle.Seats is { } seats) car["seatingCapacity"] = seats;
        if (vehicle.MileageKm is { } mileage)
        {
            car["mileageFromOdometer"] = new Dictionary<string, object?>
            {
                ["@type"] = "QuantitativeValue", ["value"] = mileage, ["unitCode"] = "KMT"
            };
        }
        AddImages(car, root, vehicle.Photos.OrderBy(photo => photo.SortOrder).Select(photo => photo.Path));

        var page = new Dictionary<string, object?>
        {
            ["@type"] = "WebPage",
            ["@id"] = pageUrl + "#webpage",
            ["url"] = pageUrl,
            ["name"] = vehicle.Name + " · " + settings.Name,
            ["inLanguage"] = NormalizeLanguage(language),
            ["isPartOf"] = Reference(root.AbsoluteUri + "#website"),
            ["about"] = Reference(pageUrl + "#vehicle"),
            ["breadcrumb"] = Reference(pageUrl + "#breadcrumb")
        };
        return Serialize(page, car, Breadcrumb(root, pageUrl, language, "/vehiculos",
            Label(PublicResources, "Catálogo de vehículos", language), vehicle.Name));
    }

    public static string Article(ExplorePlace place, BusinessSettings settings, string pageUrl, string rootUrl, string language)
    {
        var root = Root(rootUrl);
        var english = NormalizeLanguage(language) == "en";
        var title = Content(place.Title, place.TitleEn, english);
        var article = new Dictionary<string, object?>
        {
            ["@type"] = "Article",
            ["@id"] = pageUrl + "#article",
            ["url"] = pageUrl,
            ["headline"] = title,
            ["description"] = Content(place.Summary, place.SummaryEn, english),
            ["inLanguage"] = english && !string.IsNullOrWhiteSpace(place.BodyEn) ? "en" : "es",
            ["mainEntityOfPage"] = pageUrl,
            ["publisher"] = Organization(settings, root),
            ["isPartOf"] = Reference(root.AbsoluteUri + "#website")
        };
        if (place.UpdatedAtUtc != default)
        {
            var updated = DateTime.SpecifyKind(place.UpdatedAtUtc, DateTimeKind.Utc);
            article["dateModified"] = updated.ToString("O", CultureInfo.InvariantCulture);
        }
        AddImages(article, root, place.Photos.OrderBy(photo => photo.SortOrder).Select(photo => photo.Path));
        return Serialize(article, Breadcrumb(root, pageUrl, language, "/explorar",
            Label(ExploreResources, "Explorar Nicaragua", language), title));
    }

    private static Dictionary<string, object?> Organization(BusinessSettings settings, Uri root)
    {
        var organization = new Dictionary<string, object?>
        {
            ["@type"] = "Organization",
            ["@id"] = root.AbsoluteUri + "#business",
            ["name"] = settings.Name
        };
        if (Absolute(root, string.IsNullOrWhiteSpace(settings.LogoPath) ? "/images/logo.png" : settings.LogoPath) is { } logo)
        {
            organization["logo"] = logo;
            organization["image"] = logo;
        }
        return organization;
    }

    private static Dictionary<string, object?> Breadcrumb(Uri root, string pageUrl, string language, string sectionPath, string sectionName, string name) => new()
    {
        ["@type"] = "BreadcrumbList",
        ["@id"] = pageUrl + "#breadcrumb",
        ["itemListElement"] = new[]
        {
            ListItem(1, Label(PublicResources, "Inicio", language), Localized(root, "/", language)),
            ListItem(2, sectionName, Localized(root, sectionPath, language)),
            ListItem(3, name, pageUrl)
        }
    };

    private static Dictionary<string, object?> ListItem(int position, string name, string url) => new()
    {
        ["@type"] = "ListItem", ["position"] = position, ["name"] = name, ["item"] = url
    };

    private static Dictionary<string, object?> Reference(string id) => new() { ["@id"] = id };

    private static void AddText(Dictionary<string, object?> target, string property, string value)
    {
        if (!string.IsNullOrWhiteSpace(value)) target[property] = value;
    }

    private static void AddImages(Dictionary<string, object?> target, Uri root, IEnumerable<string> paths)
    {
        var images = paths.Select(path => Absolute(root, path)).OfType<string>().Distinct().ToArray();
        if (images.Length > 0) target["image"] = images;
    }

    private static string? Absolute(Uri root, string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Uri.TryCreate(root, value, out var uri)
            || uri.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(uri.UserInfo)) return null;
        return uri.AbsoluteUri;
    }

    private static string? External(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" && string.IsNullOrEmpty(uri.UserInfo)
            ? uri.AbsoluteUri : null;

    private static Uri Root(string rootUrl)
    {
        var root = new Uri(rootUrl, UriKind.Absolute);
        return new UriBuilder(root) { Query = string.Empty, Fragment = string.Empty }.Uri;
    }

    private static string Localized(Uri root, string path, string language) =>
        QueryHelpers.AddQueryString(new Uri(root, path).AbsoluteUri, "lang", NormalizeLanguage(language));

    private static string NormalizeLanguage(string language) => language.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "es";

    private static string Content(string spanish, string english, bool useEnglish) => useEnglish && !string.IsNullOrWhiteSpace(english) ? english : spanish;

    private static string Label(ResourceManager resources, string key, string language) =>
        resources.GetString(key, CultureInfo.GetCultureInfo(NormalizeLanguage(language))) ?? key;

    // Keep the default JSON encoder: HTML-sensitive characters, including '<', must remain escaped in a script element.
    private static string Serialize(params Dictionary<string, object?>[] graph) => JsonSerializer.Serialize(new Dictionary<string, object?>
    {
        ["@context"] = "https://schema.org", ["@graph"] = graph
    });
}

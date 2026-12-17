using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public static class ExploreValidationText
{
    private static readonly ResourceManager Resources = new("LRentACar.Core.Resources.ExploreValidation", typeof(ExploreValidationText).Assembly);
    private static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture)
        ?? throw new MissingManifestResourceException($"Missing explore validation resource: {key}");

    public static string Required => Get(nameof(Required));
    public static string MaximumLength => Get(nameof(MaximumLength));
    public static string OrderRange => Get(nameof(OrderRange));
    public static string Title => Get(nameof(Title));
    public static string Region => Get(nameof(Region));
    public static string Summary => Get(nameof(Summary));
    public static string Body => Get(nameof(Body));
    public static string Activities => Get(nameof(Activities));
    public static string SortOrder => Get(nameof(SortOrder));
    public static string AltText => Get(nameof(AltText));
}

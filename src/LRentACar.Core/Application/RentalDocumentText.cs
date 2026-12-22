using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public static class RentalDocumentText
{
    private static readonly ResourceManager Resources = new("LRentACar.Core.Resources.RentalDocument", typeof(RentalDocumentText).Assembly);

    public static string Get(string key, params object[] args) => GetFor(CultureInfo.CurrentUICulture, key, args);

    public static string GetFor(CultureInfo culture, string key, params object[] args)
    {
        var value = Resources.GetString(key, culture)
            ?? throw new MissingManifestResourceException($"Missing rental document resource: {key}");
        return args.Length == 0 ? value : string.Format(culture, value, args);
    }
}

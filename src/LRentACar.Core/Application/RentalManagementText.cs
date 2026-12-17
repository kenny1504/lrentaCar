using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public static class RentalManagementText
{
    private static readonly ResourceManager Resources = new("LRentACar.Core.Resources.RentalManagement", typeof(RentalManagementText).Assembly);
    public static string Get(string key, params object[] args)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture)
            ?? throw new MissingManifestResourceException($"Missing rental management resource: {key}");
        return args.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, args);
    }
    public static string Required => Get(nameof(Required));
    public static string TooLong => Get(nameof(TooLong));
    public static string QuantityInvalid => Get(nameof(QuantityInvalid));
}

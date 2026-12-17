using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public static class VehiclePlateText
{
    private static readonly ResourceManager Resources = new("LRentACar.Core.Resources.VehiclePlate", typeof(VehiclePlateText).Assembly);

    public static string Get(string key, params object[] args)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture)
            ?? throw new MissingManifestResourceException($"Missing vehicle plate resource: {key}");
        return args.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, args);
    }
}

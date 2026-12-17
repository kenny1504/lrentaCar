using System.Globalization;
using System.Resources;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class SeoText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.SeoText", typeof(SeoText).Assembly);

    public static string Get(string key, params object?[] arguments)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return arguments.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, arguments);
    }

    public static string Description(string value)
    {
        var text = string.Join(" ", value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (text.Length <= 160) return text;
        var end = text.LastIndexOf(' ', 157);
        return text[..(end > 80 ? end : 157)].TrimEnd() + "…";
    }

    public static string VehicleDescription(Vehicle vehicle, string businessName) => Description(
        string.IsNullOrWhiteSpace(vehicle.Description)
            ? Get("VehicleDescription", vehicle.Name, businessName)
            : vehicle.Description);
}

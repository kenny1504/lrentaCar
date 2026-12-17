using System.Globalization;
using System.Resources;
using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

public static class VehicleAvailabilityText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.VehicleAvailabilityText", typeof(VehicleAvailabilityText).Assembly);

    public static string Get(string key, params object?[] values)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, values);
    }

    public static string Url(string path) => QueryHelpers.AddQueryString(path, "lang", PublicText.Language);
}

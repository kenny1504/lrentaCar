using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

public static class RentalPublicText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.RentalPublicText", typeof(RentalPublicText).Assembly);

    public static string Get(string key, params object?[] values)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, values);
    }
}

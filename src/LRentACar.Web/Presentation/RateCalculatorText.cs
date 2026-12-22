using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

public static class RateCalculatorText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.RateCalculatorText", typeof(RateCalculatorText).Assembly);

    public static string Get(string key, params object?[] values)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, values);
    }
}

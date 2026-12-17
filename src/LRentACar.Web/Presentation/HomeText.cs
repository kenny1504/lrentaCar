using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

/// <summary>Localized home page copy; configured business content is preserved.</summary>
public static class HomeText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.HomeText", typeof(HomeText).Assembly);

    public static string Get(string key, params object?[] arguments)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return arguments.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, arguments);
    }
}

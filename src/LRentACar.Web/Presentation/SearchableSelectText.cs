using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

public static class SearchableSelectText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.SearchableSelectText", typeof(SearchableSelectText).Assembly);

    public static string Get(string key, params object?[] arguments)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return arguments.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, arguments);
    }
}

using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

/// <summary>Localized contact page copy, validation and prepared inquiry messages.</summary>
public static class ContactText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.ContactText", typeof(ContactText).Assembly);

    public static string Get(string key, params object?[] arguments)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return arguments.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, arguments);
    }
}

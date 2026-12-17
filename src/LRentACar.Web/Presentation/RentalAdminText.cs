using System.Globalization;
using System.Resources;
using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

public static class RentalAdminText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.RentalAdminText", typeof(RentalAdminText).Assembly);
    public static string Get(string key, params object?[] values)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, values);
    }

    public static string Url(string path) => QueryHelpers.AddQueryString(path, "lang", PublicText.Language);
    public static string Status(string status) => status is "Confirmed" or "Completed" or "Cancelled" ? Get(status) : Get("UnknownStatus");
    public static string StatusClass(string status) => status switch
    {
        "Confirmed" => "admin-badge-info",
        "Completed" => "admin-badge-success",
        "Cancelled" => "admin-badge-error",
        _ => "reservation-admin-status"
    };
}

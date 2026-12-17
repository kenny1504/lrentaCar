using System.Globalization;
using System.Resources;
using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

public static class ReservationAdminText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.ReservationAdminText", typeof(ReservationAdminText).Assembly);
    private static readonly TimeZoneInfo Managua = TimeZoneInfo.FindSystemTimeZoneById("America/Managua");

    public static string Get(string key, params object?[] values)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, values);
    }

    public static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? Get("Unspecified") : value;
    public static string CustomerName(string? value) => string.IsNullOrWhiteSpace(value) ? Get("UnnamedCustomer") : value;
    public static string Status(string value) => value is "Registered" or "Reviewed" or "Contracted" or "Cancelled" ? Get(value) : Get("UnknownStatus");
    public static string StatusClass(string status) => status switch
    {
        "Registered" => "admin-badge-warning",
        "Reviewed" => "admin-badge-info",
        "Contracted" => "admin-badge-success",
        "Cancelled" => "admin-badge-error",
        _ => "reservation-admin-status"
    };
    public static string Date(DateOnly value) => value.ToString("d MMM yyyy", CultureInfo.CurrentCulture);
    public static string CreatedAt(DateTime value) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(value, DateTimeKind.Utc), Managua)
        .ToString("d MMM yyyy, HH:mm", CultureInfo.CurrentCulture);

    public static string ListUrl(string? search = null, int page = 1, string? status = null) => QueryHelpers.AddQueryString("/admin/reservas", Parameters(search, page, status));
    public static string DetailUrl(long id, string? search = null, int page = 1, string? status = null) =>
        QueryHelpers.AddQueryString($"/admin/reservas/{id.ToString(CultureInfo.InvariantCulture)}", Parameters(search, page, status));

    private static Dictionary<string, string?> Parameters(string? search, int page, string? status) => new()
    {
        ["lang"] = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "es",
        ["search"] = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
        ["status"] = string.IsNullOrWhiteSpace(status) ? null : status,
        ["page"] = page > 1 ? page.ToString(CultureInfo.InvariantCulture) : null
    };
}

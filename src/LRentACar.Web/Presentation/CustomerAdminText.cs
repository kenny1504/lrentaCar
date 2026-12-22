using System.Globalization;
using System.Resources;
using Microsoft.AspNetCore.WebUtilities;

namespace LRentACar.Web.Presentation;

public static class CustomerAdminText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.CustomerAdminText", typeof(CustomerAdminText).Assembly);
    public static string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "es";
    public static string Get(string key, params object?[] values)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, values);
    }
    public static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? Get("Unspecified") : value;
    public static string Date(DateOnly date) => date.ToString("d MMM yyyy", CultureInfo.CurrentCulture);
    public static string HistoryUrl(Guid id, string? search = null, int customerPage = 1, int page = 1) =>
        QueryHelpers.AddQueryString($"/admin/clientes/{id:D}/contrataciones", new Dictionary<string, string?>
        {
            ["lang"] = Language,
            ["search"] = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            ["customerPage"] = customerPage > 1 ? customerPage.ToString(CultureInfo.InvariantCulture) : null,
            ["page"] = page > 1 ? page.ToString(CultureInfo.InvariantCulture) : null
        });
    public static string ListUrl(string? search = null, int page = 1) => QueryHelpers.AddQueryString("/admin/clientes", new Dictionary<string, string?>
    {
        ["lang"] = Language,
        ["search"] = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
        ["page"] = page > 1 ? page.ToString(CultureInfo.InvariantCulture) : null
    });
    public static string EditorUrl(Guid? id = null, long? reservation = null, string? returnUrl = null) =>
        QueryHelpers.AddQueryString(id.HasValue ? $"/admin/clientes/{id:D}" : "/admin/clientes/nuevo", new Dictionary<string, string?>
        {
            ["lang"] = Language,
            ["reservation"] = reservation?.ToString(CultureInfo.InvariantCulture),
            ["returnUrl"] = SafeRentalReturnUrl(returnUrl)
        });
    public static string? SafeRentalReturnUrl(string? value, Guid? customerId = null)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Contains('\\') || value.Any(char.IsControl)) return null;
        var questionMark = value.IndexOf('?');
        var path = questionMark < 0 ? value : value[..questionMark];
        if (!string.Equals(path, "/admin/contrataciones/nueva", StringComparison.Ordinal))
        {
            const string prefix = "/admin/contrataciones/";
            const string suffix = "/editar";
            if (path.Length != prefix.Length + 36 + suffix.Length
                || !path.StartsWith(prefix, StringComparison.Ordinal) || !path.EndsWith(suffix, StringComparison.Ordinal)
                || !Guid.TryParseExact(path[prefix.Length..^suffix.Length], "D", out var rentalId)) return null;
            path = $"{prefix}{rentalId:D}{suffix}";
        }
        var query = questionMark < 0 ? new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>() : QueryHelpers.ParseQuery(value[questionMark..]);
        var parameters = new Dictionary<string, string?> { ["lang"] = Language };
        if (query.TryGetValue("draft", out var draft) && Guid.TryParse(draft.ToString(), out var draftId))
            parameters["draft"] = draftId.ToString("D");
        if (query.TryGetValue("reservation", out var source) && long.TryParse(source.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var reservationId) && reservationId > 0)
            parameters["reservation"] = reservationId.ToString(CultureInfo.InvariantCulture);
        if (customerId.HasValue) parameters["customer"] = customerId.Value.ToString("D");
        else if (query.TryGetValue("customer", out var existing) && Guid.TryParse(existing.ToString(), out var existingId)) parameters["customer"] = existingId.ToString("D");
        return QueryHelpers.AddQueryString(path, parameters);
    }
}

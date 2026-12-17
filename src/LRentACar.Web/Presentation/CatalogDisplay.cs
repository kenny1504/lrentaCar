using System.Globalization;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class CatalogDisplay
{
    public static string Price(decimal? value, string currency) => value.HasValue
        ? $"{(currency == "NIO" ? "C$" : "US$")} {value.Value.ToString("N2", CultureInfo.CurrentCulture)}"
        : PublicText.Get("Consultar tarifa");
    public static string Period(string period) => PublicText.Get(period == "hour" ? "por hora" : "por día");
    public static string Currency(BusinessSettings settings, string? requested) =>
        requested?.ToUpperInvariant() == "NIO" && settings.NioEnabled ? "NIO" : settings.UsdEnabled ? "USD" : "NIO";
    public static string RentalPeriod(BusinessSettings settings, string? requested) =>
        requested == "hour" && settings.HourlyRentalEnabled ? "hour" : settings.DailyRentalEnabled ? "day" : "hour";
    public static string? WhatsApp(BusinessSettings settings, string? message = null)
    {
        var digits = new string(settings.WhatsAppNumber.Where(char.IsAsciiDigit).ToArray());
        return digits.Length is < 8 or > 15 ? null : $"https://wa.me/{digits}?text={Uri.EscapeDataString(message ?? PublicText.Get("Hola, quisiera información sobre sus vehículos en renta."))}";
    }
}

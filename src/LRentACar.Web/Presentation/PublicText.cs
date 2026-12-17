using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

/// <summary>Shared public UI resources. Business content and identifiers are preserved.</summary>
public static class PublicText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.PublicText", typeof(PublicText).Assembly);

    public static string Language => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "es";
    public static string Get(string key, params object?[] arguments)
    {
        // ResGen treats names that differ only in case as duplicates.
        var resourceKey = key switch
        {
            "por día" => "RentalPeriodPerDay",
            "por hora" => "RentalPeriodPerHour",
            "sin mínimo" => "BudgetWithoutMinimum",
            "sin máximo" => "BudgetWithoutMaximum",
            "vehículo" => "VehicleLowercase",
            _ => key
        };
        var value = Resources.GetString(resourceKey, CultureInfo.CurrentUICulture) ?? key;
        return arguments.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, arguments);
    }

    public static string Category(string value) => value.Trim().ToLowerInvariant() switch
    {
        "sedán" or "sedan" => Get("Sedán"),
        "compacto" => Get("Compacto"),
        "microbús" or "microbus" => Get("Microbús"),
        "pickup" => Get("Pickup"),
        _ => value
    };

    public static string Transmission(string value) => value.Trim().ToLowerInvariant() switch
    {
        "automática" or "automatica" => Get("Automática"),
        "manual" or "mecánica" or "mecanica" => Get("Manual"),
        "sin especificar" => Get("Sin especificar"),
        _ => value
    };

    public static string Fuel(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "gasolina" => Get("Gasolina"),
        "diésel" or "diesel" => Get("Diésel"),
        null or "" or "sin especificar" => Get("Sin especificar"),
        _ => value
    };
}

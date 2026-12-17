using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

/// <summary>
/// Resolves business copy from the configured tenure. Known legacy copy has reviewed translations;
/// custom copy remains in its original language and is never translated automatically.
/// </summary>
public static partial class BusinessText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.BusinessText", typeof(BusinessText).Assembly);
    private const string LegacyTagline = "En L Rent a Car te ayudamos a elegir la mejor opción para vos. Considerá el consumo de combustible y la comodidad que necesitás para disfrutar cada recorrido.";
    private const string ReviewedTagline = "En L Rent a Car te ayudamos a elegir la mejor opción para ti. Considera el consumo de combustible y la comodidad que necesitas para disfrutar cada recorrido.";
    private const string LegacyOfficeAddress = "Costado norte de los semaforos de linda vista en el primer callejon a mano derecha, Managua, Nicaragua, 12019";
    private const string ReviewedOfficeAddress = "Costado norte de los semáforos de Linda Vista, en el primer callejón a mano derecha, Managua, Nicaragua, 12019.";

    public static string Get(string key, params object?[] arguments)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return arguments.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, arguments);
    }

    public static string Tagline(BusinessSettings settings) =>
        string.IsNullOrWhiteSpace(settings.Tagline) ? Get("TaglineFallback") : Resolve(settings.Tagline, settings);

    public static string Description(BusinessSettings settings) => Resolve(settings.Description, settings);

    public static string Address(string? value)
    {
        var address = value?.Trim() ?? string.Empty;
        return address.Equals(LegacyOfficeAddress, StringComparison.OrdinalIgnoreCase)
            || address.Equals(ReviewedOfficeAddress, StringComparison.OrdinalIgnoreCase)
            ? Get("MainOfficeAddress") : address;
    }

    public static string Tenure(BusinessSettings settings) =>
        Get(settings.CurrentYearsInBusiness == 1 ? "TenureSingular" : "Tenure", settings.CurrentYearsInBusiness);

    public static bool IsTenureOnly(string? value) => JourneyTenure().IsMatch(value?.Trim() ?? string.Empty);

    /// <summary>Converts supported historic tenure statements to the same marker used for new copy.</summary>
    public static string NormalizeTemplate(string? value)
    {
        var text = value?.Trim() ?? string.Empty;
        var statement = JourneyTenure().Match(text);
        if (!statement.Success)
            statement = BusinessTenureStatement().Match(text);
        if (!statement.Success)
            return text;

        var count = statement.Groups["count"];
        return string.Concat(text.AsSpan(0, count.Index), "{years}", text.AsSpan(count.Index + count.Length));
    }

    public static string Resolve(string? value, BusinessSettings settings)
    {
        var text = value?.Trim() ?? string.Empty;
        if (IsKnownTagline(text))
            return Get("ReviewedTagline", settings.Name);
        if (IsTenureOnly(text))
            return Tenure(settings);

        var template = NormalizeTemplate(text);
        var years = settings.CurrentYearsInBusiness;
        template = TenureUnit().Replace(template, match => ResolveUnit(match, years));
        return TenureToken().Replace(template, years.ToString(CultureInfo.CurrentCulture));
    }

    private static string ResolveUnit(Match match, int years)
    {
        var original = match.Groups["unit"].Value;
        var unit = original.StartsWith("a", StringComparison.OrdinalIgnoreCase)
            ? years == 1 ? "año" : "años"
            : years == 1 ? "year" : "years";
        if (original.All(char.IsUpper))
            unit = unit.ToUpperInvariant();
        else if (char.IsUpper(original[0]))
            unit = char.ToUpperInvariant(unit[0]) + unit[1..];
        return match.Groups["token"].Value + match.Groups["space"].Value + unit;
    }

    private static bool IsKnownTagline(string value) =>
        value.Equals(LegacyTagline, StringComparison.OrdinalIgnoreCase)
        || value.Equals(ReviewedTagline, StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"^\s*(?<count>\d+|\{(?:years|años)\})\s+(?:años?|years?)\s+(?:acompa[ñn]ando\s+tus?\s+viajes?|sharing\s+your\s+journeys|along\s+for\s+the\s+journey)[.!]?\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex JourneyTenure();

    // Compatibility is deliberately limited to complete business-tenure statements. A paragraph
    // about vehicle ages or an employee's experience is never rewritten; custom copy uses {years}.
    [GeneratedRegex(@"^\s*(?:(?:(?:tenemos|contamos\s+con|con|(?:el|nuestro|este)\s+negocio\s+(?:tiene|cuenta\s+con)|(?:la|nuestra|esta)\s+(?:empresa|rentadora)\s+(?:tiene|cuenta\s+con))\s+)?(?:más\s+de\s+)?(?<count>\d{1,4}|\{(?:years|años)\})\s+años?\s+(?:de\s+(?:experiencia|trayectoria|existencia|antigüedad)|en\s+el\s+mercado)|(?:(?:we\s+have|with|(?:the|our)\s+(?:company|business|rental\s+company)\s+has)\s+)?(?:over\s+)?(?<count>\d{1,4}|\{(?:years|años)\})\s+years?\s+(?:of\s+(?:experience|service)|in\s+business))[.!]?\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex BusinessTenureStatement();

    [GeneratedRegex(@"(?<token>\{(?:years|años)\})(?<space>\s+)(?<unit>años?|years?)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TenureUnit();

    [GeneratedRegex(@"\{(?:years|años)\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TenureToken();
}

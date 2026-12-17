using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public sealed record PhoneCountry(
    string Code,
    string CallingCode,
    string NationalPrefix,
    string LeadingDigits,
    string PossibleLengths,
    bool IsMainCountry,
    string NationalNumberPattern,
    string GeneralNumberPattern = "")
{
    private static readonly ResourceManager Names = new("LRentACar.Core.Resources.PhoneCountries", typeof(PhoneCountry).Assembly);

    public string NameEs => Name(CultureInfo.GetCultureInfo("es"));
    public string NameEn => Name(CultureInfo.GetCultureInfo("en"));
    public string DisplayName => Name(CultureInfo.CurrentUICulture);

    public bool HasPossibleLength(int length) => PossibleLengths.Split(',').Any(value =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var possible) && possible == length);

    private string Name(CultureInfo culture) => Names.GetString(Code, culture)
        ?? throw new MissingManifestResourceException($"Missing phone country resource: {Code}");
}

public static partial class PhoneCountries
{
    public static PhoneCountry Default => Find("NI")!;

    public static PhoneCountry? Find(string? code) => All.FirstOrDefault(country =>
        string.Equals(country.Code, code, StringComparison.OrdinalIgnoreCase));
}

using System.Text.RegularExpressions;

namespace LRentACar.Core;

public sealed record PhoneNumberParts(PhoneCountry Country, string NationalNumber);

/// <summary>Separates the editable national number from its calling code without changing persisted contracts.</summary>
public static class PhoneNumbers
{
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(100);

    public static PhoneNumberParts Split(string? value, string defaultCountry = "NI")
    {
        var country = PhoneCountries.Find(defaultCountry) ?? PhoneCountries.Default;
        var input = value?.Trim() ?? string.Empty;
        if (!TryDigits(input, out var digits, out var isInternational)) return new(country, input);
        if (digits.Length == 0) return new(country, input);

        // Local numbers keep their current country. Only stored numbers whose length is
        // incompatible with that country are considered legacy international digits.
        if (!isInternational && country.HasPossibleLength(NationalDigits(country, digits).Length))
            return new(country, NationalDigits(country, digits));

        return TrySplitInternational(digits, country, !isInternational, out var parts)
            ? parts
            : new(country, input);
    }

    public static string Compose(PhoneCountry country, string? nationalNumber)
    {
        var input = nationalNumber?.Trim() ?? string.Empty;
        if (input.Length == 0) return string.Empty;
        if (!TryDigits(input, out var digits, out var isInternational)) return input;
        if (digits.Length == 0) return input;

        if (isInternational)
        {
            if (!TrySplitInternational(digits, country, false, out var parts)) return input;
            return "+" + parts.Country.CallingCode + NationalDigits(parts.Country, parts.NationalNumber);
        }

        // Accept a full number pasted without '+' when the selected country's calling
        // code and national length identify it unambiguously; never infer another country here.
        if (!country.HasPossibleLength(digits.Length) && digits.StartsWith(country.CallingCode, StringComparison.Ordinal))
        {
            var remainder = digits[country.CallingCode.Length..];
            if (country.HasPossibleLength(NationalDigits(country, remainder).Length)) digits = remainder;
        }
        return "+" + country.CallingCode + NationalDigits(country, digits);
    }

    public static bool IsPossible(PhoneCountry country, string? nationalNumber)
    {
        if (string.IsNullOrWhiteSpace(nationalNumber)) return true;
        var composed = Compose(country, nationalNumber);
        if (!TryDigits(composed, out var digits, out var isInternational) || !isInternational || digits.Length > 15)
            return false;
        if (!TrySplitInternational(digits, country, false, out var parts)) return false;
        return parts.Country.HasPossibleLength(NationalDigits(parts.Country, parts.NationalNumber).Length);
    }

    private static bool TrySplitInternational(string digits, PhoneCountry preferred, bool requirePossibleLength, out PhoneNumberParts parts)
    {
        foreach (var group in PhoneCountries.All
                     .Where(country => digits.StartsWith(country.CallingCode, StringComparison.Ordinal))
                     .GroupBy(country => country.CallingCode)
                     .OrderByDescending(group => group.Key.Length))
        {
            var national = digits[group.Key.Length..];
            if (national.Length == 0) continue;
            var candidates = group.Where(country => !requirePossibleLength || country.HasPossibleLength(national.Length)).ToArray();
            if (candidates.Length == 0) continue;
            var country = SelectCountry(candidates, national, preferred);
            parts = new(country, NationalDigits(country, national));
            return true;
        }
        parts = new(preferred, digits);
        return false;
    }

    private static PhoneCountry SelectCountry(PhoneCountry[] countries, string national, PhoneCountry preferred)
    {
        var leading = countries.Where(country => country.LeadingDigits.Length > 0)
            .Select(country => (Country: country, Match: Match(national, country.LeadingDigits, false)))
            .Where(candidate => candidate.Match.Success)
            .OrderByDescending(candidate => candidate.Match.Length)
            .FirstOrDefault();
        if (leading.Country is not null) return leading.Country;

        var matching = countries.Where(country => country.NationalNumberPattern.Length > 0 &&
            Match(national, country.NationalNumberPattern, true).Success).ToArray();
        return matching.FirstOrDefault(country => country.Code == preferred.Code)
            ?? matching.FirstOrDefault(country => country.IsMainCountry)
            ?? matching.FirstOrDefault()
            ?? countries.FirstOrDefault(country => country.Code == preferred.Code)
            ?? countries.FirstOrDefault(country => country.IsMainCountry)
            ?? countries[0];
    }

    private static Match Match(string value, string pattern, bool full) => Regex.Match(value,
        "^(?:" + pattern + ")" + (full ? "$" : string.Empty), RegexOptions.CultureInvariant, MatchTimeout);

    private static string NationalDigits(PhoneCountry country, string digits)
    {
        var prefix = country.NationalPrefix;
        // Italy has no national prefix in the source: its significant leading zero stays intact.
        if (prefix.Length > 0 && digits.StartsWith(prefix, StringComparison.Ordinal) &&
            country.HasPossibleLength(digits.Length - prefix.Length))
        {
            // Variable-length plans (DE/AU) may accept both lengths, so length alone
            // cannot identify a dialling prefix. Keep an already valid national pattern;
            // otherwise remove the prefix when the remaining length is possible.
            var isNationalNumber = country.HasPossibleLength(digits.Length) &&
                country.GeneralNumberPattern.Length > 0 && Match(digits, country.GeneralNumberPattern, true).Success;
            if (!isNationalNumber) return digits[prefix.Length..];
        }
        return digits;
    }

    private static bool TryDigits(string value, out string digits, out bool isInternational)
    {
        var input = value.Trim();
        isInternational = input.StartsWith('+') || input.StartsWith("00", StringComparison.Ordinal);
        var start = input.StartsWith('+') ? 1 : 0;
        var collected = new System.Text.StringBuilder(input.Length);
        for (var index = start; index < input.Length; index++)
        {
            var character = input[index];
            if (character is >= '0' and <= '9') collected.Append(character);
            else if (!char.IsWhiteSpace(character) && character is not ('(' or ')' or '-' or '.'))
            {
                digits = string.Empty;
                return false;
            }
        }
        digits = collected.ToString();
        if (input.StartsWith("00", StringComparison.Ordinal)) digits = digits[2..];
        return true;
    }
}

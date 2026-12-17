using System.ComponentModel.DataAnnotations;

namespace LRentACar.Core;

public static class VehiclePlatePolicy
{
    public const int MaxPlateLength = 20;

    // Spaces and hyphens are presentation separators, not different registrations.
    public static string Normalize(string? plate) => string.Concat((plate ?? string.Empty)
        .Where(character => !char.IsWhiteSpace(character) && character != '-')).ToUpperInvariant();

    public static IEnumerable<ValidationResult> ValidateUnits(Vehicle vehicle)
    {
        var active = vehicle.Units.Where(unit => unit.IsActive).ToArray();
        if (active.Length != vehicle.Quantity)
            yield return new ValidationResult(VehiclePlateText.Get("PlateCount", vehicle.Quantity), [nameof(Vehicle.Units)]);

        if (active.Any(unit => string.IsNullOrWhiteSpace(unit.Plate)))
            yield return new ValidationResult(VehiclePlateText.Get("PlateRequired"), [nameof(Vehicle.Units)]);

        if (active.Any(unit => !string.IsNullOrWhiteSpace(unit.Plate) && !IsValid(unit.Plate)))
            yield return new ValidationResult(VehiclePlateText.Get("PlateInvalid", MaxPlateLength), [nameof(Vehicle.Units)]);

        var normalized = active.Select(unit => Normalize(unit.Plate)).Where(value => value.Length > 0).ToArray();
        if (normalized.Distinct(StringComparer.Ordinal).Count() != normalized.Length)
            yield return new ValidationResult(VehiclePlateText.Get("PlateDuplicate"), [nameof(Vehicle.Units)]);

        if (active.Any(unit => unit.Id == Guid.Empty) || active.Select(unit => unit.Id).Distinct().Count() != active.Length)
            yield return new ValidationResult(VehiclePlateText.Get("UnitsChanged"), [nameof(Vehicle.Units)]);
    }

    public static bool IsValid(string plate) => plate.Trim().Length is > 0 and <= MaxPlateLength
        && Normalize(plate).Length > 0
        && plate.All(character => char.IsAsciiLetterOrDigit(character) || character is ' ' or '-');
}

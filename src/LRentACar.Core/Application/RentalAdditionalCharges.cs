namespace LRentACar.Core;

public sealed record RentalAdditionalCharge(string Description, decimal Amount);

// The company can add any agreed concept, independently of the pickup and return places.
public static class RentalAdditionalCharges
{
    public const decimal MaximumAmount = 9999999999999999.99m;
    public const int MaximumDescriptionLength = 500;
    public const int MaximumCount = 100;

    public static IReadOnlyList<RentalAdditionalCharge> Validate(IReadOnlyList<RentalAdditionalCharge>? charges)
    {
        if (charges is null || charges.Count == 0) return [];
        if (charges.Count > MaximumCount) throw Error("AdditionalChargesTooMany");
        var normalized = charges.Select(Normalize).ToArray();
        _ = Total(normalized);
        return Array.AsReadOnly(normalized);
    }

    public static decimal Total(IReadOnlyList<RentalAdditionalCharge>? charges)
    {
        var total = charges?.Sum(charge => charge.Amount) ?? 0m;
        if (total > MaximumAmount) throw Error("AdditionalChargesTotalInvalid");
        return total;
    }

    public static decimal ServiceTotal(ReservationQuote quote, IReadOnlyList<RentalAdditionalCharge>? charges)
    {
        var total = quote.Total + Total(charges);
        if (total > MaximumAmount) throw Error("AdditionalChargesTotalInvalid");
        return total;
    }

    private static RentalAdditionalCharge Normalize(RentalAdditionalCharge charge)
    {
        if (charge is null) throw Error("AdditionalChargeInvalid");
        if (charge.Amount <= 0m || charge.Amount > MaximumAmount || decimal.Round(charge.Amount, 2) != charge.Amount)
            throw Error("AdditionalChargeAmountInvalid");
        var description = charge.Description?.Trim() ?? string.Empty;
        if (description.Length == 0) throw Error("AdditionalChargeDescriptionRequired");
        if (description.Length > MaximumDescriptionLength || description.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
            throw Error("AdditionalChargeDescriptionInvalid");
        return charge with { Description = description };
    }

    private static CatalogValidationException Error(string key) => new(RentalManagementText.Get(key));
}

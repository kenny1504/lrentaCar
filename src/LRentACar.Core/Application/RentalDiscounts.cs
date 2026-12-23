namespace LRentACar.Core;

public sealed record RentalDiscount(string Description, decimal Amount);

// Discounts are agreed fixed amounts in the rental currency; the USD deposit is unaffected.
public static class RentalDiscounts
{
    public const decimal MaximumAmount = RentalAdditionalCharges.MaximumAmount;
    public const int MaximumDescriptionLength = RentalAdditionalCharges.MaximumDescriptionLength;
    public const int MaximumCount = RentalAdditionalCharges.MaximumCount;

    public static IReadOnlyList<RentalDiscount> Validate(IReadOnlyList<RentalDiscount>? discounts)
    {
        if (discounts is null || discounts.Count == 0) return [];
        if (discounts.Count > MaximumCount) throw Error("DiscountsTooMany");
        var normalized = discounts.Select(Normalize).ToArray();
        _ = Total(normalized);
        return Array.AsReadOnly(normalized);
    }

    public static decimal Total(IReadOnlyList<RentalDiscount>? discounts)
    {
        var total = discounts?.Sum(discount => discount.Amount) ?? 0m;
        if (total > MaximumAmount) throw Error("DiscountsTotalInvalid");
        return total;
    }

    public static decimal ServiceTotal(ReservationQuote quote, IReadOnlyList<RentalAdditionalCharge>? charges,
        IReadOnlyList<RentalDiscount>? discounts)
    {
        var total = RentalAdditionalCharges.ServiceTotal(quote, charges) - Total(discounts);
        if (total < 0m) throw Error("DiscountsExceedTotal");
        return total;
    }

    private static RentalDiscount Normalize(RentalDiscount discount)
    {
        if (discount is null) throw Error("DiscountInvalid");
        if (discount.Amount <= 0m || discount.Amount > MaximumAmount || decimal.Round(discount.Amount, 2) != discount.Amount)
            throw Error("DiscountAmountInvalid");
        var description = discount.Description?.Trim() ?? string.Empty;
        if (description.Length == 0) throw Error("DiscountDescriptionRequired");
        if (description.Length > MaximumDescriptionLength || description.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t')))
            throw Error("DiscountDescriptionInvalid");
        return discount with { Description = description };
    }

    private static CatalogValidationException Error(string key) => new(RentalManagementText.Get(key));
}

using System.Globalization;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public sealed class RentalChargeInput
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;
    // Keep incomplete input intact when another row is added or removed.
    public string Amount { get; set; } = string.Empty;
    public string? Error { get; set; }

    public RentalAdditionalCharge ToCharge(bool discountMode = false)
    {
        if (!decimal.TryParse(Amount, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var amount))
            throw new CatalogValidationException(RentalAdminText.Get(discountMode ? "InvalidDiscountAmount" : "InvalidAdditionalChargeAmount"));
        return new RentalAdditionalCharge(Description, amount);
    }

    public static RentalChargeInput FromCharge(RentalAdditionalCharge charge) => new()
    { Description = charge.Description, Amount = charge.Amount.ToString("0.00", CultureInfo.InvariantCulture) };

    public RentalDiscount ToDiscount()
    {
        var value = ToCharge(discountMode: true);
        return new RentalDiscount(value.Description, value.Amount);
    }

    public static RentalChargeInput FromDiscount(RentalDiscount discount) => new()
    { Description = discount.Description, Amount = discount.Amount.ToString("0.00", CultureInfo.InvariantCulture) };
}

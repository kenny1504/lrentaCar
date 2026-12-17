namespace LRentACar.Core;

// Identifies off-site places for the informational notice shown on public requests.
public static class ReservationLocationCharges
{
    public static bool RequiresAssessment(string? pickupPlaceCode, string? returnPlaceCode) =>
        IsOutsideLocal(pickupPlaceCode) || IsOutsideLocal(returnPlaceCode);

    public static bool RequiresAssessment(ReservationQuote quote) =>
        RequiresAssessment(quote.PickupPlaceCode, quote.ReturnPlaceCode);

    private static bool IsOutsideLocal(string? code) => !string.IsNullOrWhiteSpace(code)
        && !string.Equals(code.Trim(), ReservationPlaces.LocalCode, StringComparison.OrdinalIgnoreCase);
}

namespace LRentACar.Core;

public sealed record RateCalculatorSelection(
    Guid VehicleId, DateOnly PickupDate, DateOnly ReturnDate, string Currency = "USD", string Period = "day");

public sealed record RateCalculatorQuote(
    Guid VehicleId, string VehicleName, string? VehiclePhotoPath,
    DateOnly PickupDate, DateOnly ReturnDate, string Currency, string Period,
    int RentalUnits, int? MinimumRentalDays, decimal UnitPrice, decimal RentalSubtotal,
    decimal? DepositUsd, bool? InsuranceIncluded)
{
    public int RentalDays => ReturnDate.DayNumber - PickupDate.DayNumber;
    public ReservationPaymentTotals PaymentTotals => ReservationPaymentTotals.Calculate(Currency, RentalSubtotal, DepositUsd);
}

public interface IAdminRateCalculatorService
{
    Task<RateCalculatorQuote> CalculateAsync(RateCalculatorSelection selection, CancellationToken ct = default);
}

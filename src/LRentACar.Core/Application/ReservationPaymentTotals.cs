namespace LRentACar.Core;

public sealed record ReservationPaymentTotals(string RentalCurrency, decimal RentalSubtotal, decimal? DepositUsd)
{
    public bool HasKnownDeposit => DepositUsd.HasValue;
    public bool UsesSeparateCurrencies => RentalCurrency == "NIO" && HasKnownDeposit;
    public decimal? TotalUsd => RentalCurrency == "USD" && DepositUsd is { } deposit ? RentalSubtotal + deposit : null;

    public static ReservationPaymentTotals Calculate(string rentalCurrency, decimal rentalSubtotal, decimal? depositUsd) =>
        new(rentalCurrency.Trim().ToUpperInvariant(), rentalSubtotal, depositUsd);
}

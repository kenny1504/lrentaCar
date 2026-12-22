using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class AdminRateCalculatorService(IDbContextFactory<RentalsDbContext> contextFactory) : IAdminRateCalculatorService
{
    public async Task<RateCalculatorQuote> CalculateAsync(RateCalculatorSelection selection, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(selection);
        var rentalSelection = new ReservationSelection
        {
            VehicleId = selection.VehicleId,
            PickupDate = selection.PickupDate,
            ReturnDate = selection.ReturnDate,
            Currency = selection.Currency,
            Period = selection.Period
        };

        await using var db = await contextFactory.CreateDbContextAsync(ct);
        // Share the current pricing rules without checking capacity or recording a reservation.
        var (quote, _) = await ReservationService.BuildQuoteAsync(db, rentalSelection, ct, requirePublished: false);
        return new RateCalculatorQuote(quote.VehicleId, quote.VehicleName, quote.VehiclePhotoPath,
            DateOnly.FromDateTime(quote.PickupAt), DateOnly.FromDateTime(quote.ReturnAt), quote.Currency, quote.Period,
            quote.RentalUnits, quote.MinimumRentalDays, quote.UnitPrice, quote.Total, quote.DepositUsd, quote.InsuranceIncluded);
    }
}

using LRentACar.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class VehicleAvailabilityService(IDbContextFactory<RentalsDbContext> contextFactory) : IVehicleAvailabilityService
{
    public async Task<VehicleAvailability> GetAvailabilityAsync(Guid vehicleId, DateOnly pickupDate, DateOnly returnDate,
        CancellationToken ct = default)
    {
        if (pickupDate < BusinessCalendar.Today)
            throw new CatalogValidationException(ReservationMessageText.Get("PickupDatePast"));
        if (returnDate <= pickupDate)
            throw new CatalogValidationException(ReservationMessageText.Get("ReturnDateAfterPickup"));
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await VehicleAvailabilityQueries.GetAsync(db, vehicleId,
            pickupDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
            returnDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified), ct, requirePublished: true);
    }
}

internal static class VehicleAvailabilityQueries
{
    internal static async Task<VehicleAvailability> GetAsync(RentalsDbContext db, Guid vehicleId, DateTime pickup,
        DateTime returned, CancellationToken ct, bool requirePublished = false)
    {
        var quantity = await db.Vehicles.AsNoTracking()
            .Where(v => v.Id == vehicleId && (!requirePublished || v.IsPublished))
            .Select(v => (int?)v.Quantity).SingleOrDefaultAsync(ct)
            ?? throw new CatalogValidationException(RentalManagementText.Get(requirePublished ? "VehicleNotPublished" : "VehicleNotFound"));
        var rentals = await db.RentalServices.AsNoTracking()
            .Where(r => r.VehicleId == vehicleId && r.Status == RentalStatuses.Confirmed
                && r.PickupAt < returned && r.ReturnAt > pickup)
            .Select(r => new RentalOccupancy(r.PickupAt, r.ReturnAt)).ToListAsync(ct);
        return new VehicleAvailability(quantity, RentalCapacity.AvailableUnits(quantity, pickup, returned, rentals));
    }

    internal static async Task EnsureAvailableAsync(RentalsDbContext db, Guid vehicleId, DateTime pickup,
        DateTime returned, CancellationToken ct)
    {
        var availability = await GetAsync(db, vehicleId, pickup, returned, ct);
        if (!availability.IsAvailable)
            throw new CatalogValidationException(RentalManagementText.Get("VehicleUnavailable"));
    }
}

internal static class RentalVehicleLock
{
    internal static Task AcquireAsync(RentalsDbContext db, Guid vehicleId, CancellationToken ct) =>
        AcquireResourceAsync(db, $"rental-vehicle:{vehicleId:N}", ct);

    internal static async Task AcquireResourceAsync(RentalsDbContext db, string resource, CancellationToken ct)
    {
        try
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"DECLARE @result int; EXEC @result = sys.sp_getapplock @Resource={resource}, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000; IF @result < 0 THROW 51000, 'Rental operation lock unavailable.', 1;", ct);
        }
        catch (SqlException exception) when (exception.Number is 51000 or 1205)
        { throw new CatalogValidationException(RentalManagementText.Get("OperationBusy"), exception); }
    }
}

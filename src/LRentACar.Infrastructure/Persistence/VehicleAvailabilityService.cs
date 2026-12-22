using LRentACar.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class VehicleAvailabilityService(IDbContextFactory<RentalsDbContext> contextFactory)
    : IVehicleAvailabilityService, IAdminVehicleAvailabilityService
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

    public async Task<VehicleAvailabilityMonth> GetMonthAsync(Guid vehicleId, int year, int month,
        CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9998);
        var monthStart = new DateOnly(year, month, 1);
        var pickup = monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var returned = pickup.AddMonths(1);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var vehicle = await db.Vehicles.AsNoTracking().Where(v => v.Id == vehicleId)
            .Select(v => new { v.Name, v.Quantity }).SingleOrDefaultAsync(ct)
            ?? throw new CatalogValidationException(RentalManagementText.Get("VehicleNotFound"));
        var rentals = await db.RentalServices.AsNoTracking()
            .Where(r => r.VehicleId == vehicleId && r.Status == RentalStatuses.Confirmed
                && r.PickupAt < returned && r.ReturnAt > pickup)
            .OrderBy(r => r.PickupAt).ThenBy(r => r.Number)
            .Select(r => new { r.Id, r.Number, r.PickupAt, r.ReturnAt, r.VehiclePlate }).ToListAsync(ct);
        var occupancy = rentals.Select(r => new RentalOccupancy(r.PickupAt, r.ReturnAt));
        var days = RentalCapacity.MonthlyAvailability(vehicle.Quantity, year, month, occupancy);
        var commitments = rentals.Select(r => new VehicleAvailabilityRental(r.Id, r.Number,
            DateOnly.FromDateTime(r.PickupAt), DateOnly.FromDateTime(r.ReturnAt), r.VehiclePlate)).ToArray();
        return new VehicleAvailabilityMonth(vehicleId, vehicle.Name, monthStart, vehicle.Quantity,
            days, Array.AsReadOnly(commitments));
    }
}

internal static class VehicleAvailabilityQueries
{
    internal static async Task<VehicleAvailability> GetAsync(RentalsDbContext db, Guid vehicleId, DateTime pickup,
        DateTime returned, CancellationToken ct, bool requirePublished = false, Guid? excludedRentalId = null)
    {
        var inventory = await db.Vehicles.AsNoTracking()
            .Where(v => v.Id == vehicleId && (!requirePublished || v.IsPublished))
            .Select(v => new
            {
                v.Quantity,
                RegisteredUnits = db.VehicleUnits.Count(unit => unit.VehicleId == v.Id && unit.IsActive),
                FreeUnits = db.VehicleUnits.Count(unit => unit.VehicleId == v.Id && unit.IsActive
                    && !db.RentalServices.Any(r => r.Id != excludedRentalId && r.VehicleUnitId == unit.Id && r.Status == RentalStatuses.Confirmed
                        && r.PickupAt < returned && r.ReturnAt > pickup))
            }).SingleOrDefaultAsync(ct)
            ?? throw new CatalogValidationException(RentalManagementText.Get(requirePublished ? "VehicleNotPublished" : "VehicleNotFound"));
        var rentals = await db.RentalServices.AsNoTracking()
            .Where(r => r.Id != excludedRentalId && r.VehicleId == vehicleId && r.Status == RentalStatuses.Confirmed
                && r.PickupAt < returned && r.ReturnAt > pickup)
            .Select(r => new RentalOccupancy(r.PickupAt, r.ReturnAt)).ToListAsync(ct);
        var available = RentalCapacity.AvailableUnits(inventory.Quantity, pickup, returned, rentals);
        // A single physical unit must be free for the entire rental, even when the aggregate daily peak has room.
        // Until legacy records have all their plates, preserve their existing quantity based public availability.
        if (inventory.RegisteredUnits == inventory.Quantity)
            available = Math.Min(available, inventory.FreeUnits);
        return new VehicleAvailability(inventory.Quantity, available);
    }

    internal static async Task EnsureAvailableAsync(RentalsDbContext db, Guid vehicleId, DateTime pickup,
        DateTime returned, CancellationToken ct, Guid? excludedRentalId = null)
    {
        var availability = await GetAsync(db, vehicleId, pickup, returned, ct, excludedRentalId: excludedRentalId);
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

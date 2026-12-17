namespace LRentACar.Core;

public sealed record VehicleAvailability(int TotalUnits, int AvailableUnits)
{
    public bool IsAvailable => AvailableUnits > 0;
}

public interface IVehicleAvailabilityService
{
    Task<VehicleAvailability> GetAvailabilityAsync(Guid vehicleId, DateOnly pickupDate, DateOnly returnDate,
        CancellationToken ct = default);
}

public sealed record VehicleAvailabilityDay(DateOnly Date, int AvailableUnits);

public sealed record VehicleAvailabilityRental(Guid Id, string Number, DateOnly PickupDate, DateOnly ReturnDate,
    string? VehiclePlate = null);

public sealed record VehicleAvailabilityMonth(Guid VehicleId, string VehicleName, DateOnly MonthStart, int TotalUnits,
    IReadOnlyList<VehicleAvailabilityDay> Days, IReadOnlyList<VehicleAvailabilityRental> Rentals);

public interface IAdminVehicleAvailabilityService
{
    Task<VehicleAvailabilityMonth> GetMonthAsync(Guid vehicleId, int year, int month, CancellationToken ct = default);
}

public sealed record RentalOccupancy(DateTime PickupAt, DateTime ReturnAt);

public static class RentalCapacity
{
    public static IReadOnlyList<VehicleAvailabilityDay> MonthlyAvailability(int quantity, int year, int month,
        IEnumerable<RentalOccupancy> rentals)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9998);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
        ArgumentNullException.ThrowIfNull(rentals);
        var occupancy = rentals.ToArray();
        var monthStart = new DateOnly(year, month, 1);
        var days = new VehicleAvailabilityDay[DateTime.DaysInMonth(year, month)];
        for (var index = 0; index < days.Length; index++)
        {
            var date = monthStart.AddDays(index);
            var pickup = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
            days[index] = new VehicleAvailabilityDay(date,
                AvailableUnits(quantity, pickup, pickup.AddDays(1), occupancy));
        }
        return Array.AsReadOnly(days);
    }

    public static int AvailableUnits(int quantity, DateTime pickup, DateTime returned, IEnumerable<RentalOccupancy> rentals)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);
        if (returned <= pickup) throw new ArgumentException("The return must be after pickup.", nameof(returned));
        ArgumentNullException.ThrowIfNull(rentals);
        var overlapping = rentals.Where(r => r.PickupAt < returned && r.ReturnAt > pickup)
            .Select(r => new RentalOccupancy(r.PickupAt < pickup ? pickup : r.PickupAt,
                r.ReturnAt > returned ? returned : r.ReturnAt));
        return Math.Max(0, quantity - PeakOccupancy(overlapping));
    }

    public static int PeakOccupancy(IEnumerable<RentalOccupancy> rentals)
    {
        ArgumentNullException.ThrowIfNull(rentals);
        var events = new List<(DateTime At, int Change)>();
        foreach (var rental in rentals)
        {
            if (rental.ReturnAt <= rental.PickupAt)
                throw new ArgumentException("A rental must return after pickup.", nameof(rentals));
            events.Add((rental.PickupAt, 1));
            events.Add((rental.ReturnAt, -1));
        }

        var occupied = 0;
        var peak = 0;
        // Releases precede pickups on the same date: adjacent rentals can reuse a unit.
        foreach (var change in events.OrderBy(e => e.At).ThenBy(e => e.Change))
        {
            occupied += change.Change;
            peak = Math.Max(peak, occupied);
        }
        return peak;
    }
}

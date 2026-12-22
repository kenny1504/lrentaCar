using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class AdminDashboardService(IDbContextFactory<RentalsDbContext> contextFactory, TimeProvider timeProvider)
    : IAdminDashboardService
{
    private static readonly TimeZoneInfo Managua = TimeZoneInfo.FindSystemTimeZoneById("America/Managua");

    public async Task<AdminDashboardReport> GetAsync(int year, int month, string currency, CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow();
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, Managua).DateTime);
        ArgumentOutOfRangeException.ThrowIfLessThan(year, 2000);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(year, today.Year + 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(month, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
        currency = currency?.Trim().ToUpperInvariant() ?? string.Empty;
        if (currency is not ("USD" or "NIO"))
            throw new ArgumentException("The dashboard currency must be USD or NIO.", nameof(currency));

        var todayStart = today.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        var yearStart = new DateTime(year, 1, 1);
        var yearEnd = yearStart.AddYears(1);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var fleet = await GetFleetAsync(db, todayStart, ct);
        var attention = await GetAttentionAsync(db, todayStart, ct);
        var yearRentals = db.RentalServices.AsNoTracking()
            .Where(r => r.Status != RentalStatuses.Cancelled && r.Currency == currency
                && r.PickupAt >= yearStart && r.PickupAt < yearEnd);
        var monthRows = await yearRentals.GroupBy(r => r.PickupAt.Month)
            .Select(group => new DashboardMonthSummary(group.Key, group.Count(), group.Sum(r => r.Total)))
            .ToListAsync(ct);
        var months = Enumerable.Range(1, 12)
            .Select(number => monthRows.SingleOrDefault(row => row.Month == number)
                ?? new DashboardMonthSummary(number, 0, 0m)).ToArray();
        var previous = month > 1 ? months[month - 2] : await GetPreviousDecemberAsync(db, year, currency, ct);
        var selected = months[month - 1];
        var period = new DashboardPeriodSummary(selected.RentalCount, selected.ContractedValue,
            previous.RentalCount, previous.ContractedValue);
        var ranking = await GetRankingAsync(db, yearRentals, ct);
        var returns = await GetUpcomingReturnsAsync(db, todayStart, ct);
        return new AdminDashboardReport(year, month, currency, today, now, fleet, period, attention,
            Array.AsReadOnly(months), ranking, returns);
    }

    private static async Task<DashboardFleetSummary> GetFleetAsync(RentalsDbContext db, DateTime today,
        CancellationToken ct)
    {
        // Match the existing date-based availability for every catalogue entry, including unpublished entries.
        // Historical rentals without an assigned plate still consume one unit of their model's capacity.
        var inventory = await db.Vehicles.AsNoTracking().Select(vehicle => new
        {
            vehicle.Quantity,
            RegisteredUnits = db.VehicleUnits.Count(unit => unit.VehicleId == vehicle.Id && unit.IsActive),
            RentedUnits = db.RentalServices.Count(r => r.VehicleId == vehicle.Id
                && r.Status == RentalStatuses.Confirmed && r.PickupAt <= today && r.ReturnAt > today)
        }).ToListAsync(ct);
        var total = inventory.Sum(vehicle => vehicle.Quantity);
        var rented = inventory.Sum(vehicle => Math.Min(vehicle.Quantity, vehicle.RentedUnits));
        var unregistered = inventory.Sum(vehicle => Math.Max(0, vehicle.Quantity - vehicle.RegisteredUnits));
        return new DashboardFleetSummary(total, rented, total - rented, inventory.Count, unregistered);
    }

    private static async Task<DashboardAttentionSummary> GetAttentionAsync(RentalsDbContext db, DateTime today,
        CancellationToken ct)
    {
        var sevenDays = today.AddDays(7);
        var counts = await db.RentalServices.AsNoTracking().Where(r => r.Status == RentalStatuses.Confirmed)
            .GroupBy(_ => 1).Select(group => new
            {
                Pickups = group.Count(r => r.PickupAt >= today && r.PickupAt < sevenDays),
                Returns = group.Count(r => r.ReturnAt >= today && r.ReturnAt < sevenDays),
                PendingClosure = group.Count(r => r.ReturnAt < today)
            }).SingleOrDefaultAsync(ct);
        var requests = await db.Reservations.AsNoTracking()
            .CountAsync(r => r.Status == ReservationStatuses.Registered, ct);
        return new DashboardAttentionSummary(counts?.Pickups ?? 0, counts?.Returns ?? 0,
            counts?.PendingClosure ?? 0, requests);
    }

    private static async Task<DashboardMonthSummary> GetPreviousDecemberAsync(RentalsDbContext db, int year,
        string currency, CancellationToken ct)
    {
        var start = new DateTime(year - 1, 12, 1);
        var end = start.AddMonths(1);
        return await db.RentalServices.AsNoTracking()
            .Where(r => r.Status != RentalStatuses.Cancelled && r.Currency == currency
                && r.PickupAt >= start && r.PickupAt < end)
            .GroupBy(_ => 12)
            .Select(group => new DashboardMonthSummary(group.Key, group.Count(), group.Sum(r => r.Total)))
            .SingleOrDefaultAsync(ct) ?? new DashboardMonthSummary(12, 0, 0m);
    }

    private static async Task<IReadOnlyList<DashboardVehicleRanking>> GetRankingAsync(RentalsDbContext db,
        IQueryable<RentalServiceRecord> yearRentals, CancellationToken ct)
    {
        var top = await yearRentals.GroupBy(r => r.VehicleId).Select(group => new
        {
            VehicleId = group.Key,
            SnapshotName = group.Max(r => r.VehicleName),
            RentalCount = group.Count(),
            ContractedValue = group.Sum(r => r.Total)
        }).OrderByDescending(row => row.RentalCount).ThenByDescending(row => row.ContractedValue)
            .ThenBy(row => row.VehicleId).Take(5).ToListAsync(ct);
        var ids = top.Select(row => row.VehicleId).ToArray();
        var names = await db.Vehicles.AsNoTracking().Where(vehicle => ids.Contains(vehicle.Id))
            .Select(vehicle => new { vehicle.Id, vehicle.Name }).ToDictionaryAsync(vehicle => vehicle.Id, vehicle => vehicle.Name, ct);
        return Array.AsReadOnly(top.Select(row => new DashboardVehicleRanking(row.VehicleId,
            names.GetValueOrDefault(row.VehicleId) ?? row.SnapshotName ?? string.Empty,
            row.RentalCount, row.ContractedValue)).ToArray());
    }

    private static async Task<IReadOnlyList<DashboardReturnItem>> GetUpcomingReturnsAsync(RentalsDbContext db,
        DateTime today, CancellationToken ct)
    {
        var sevenDays = today.AddDays(7);
        var rows = await db.RentalServices.AsNoTracking()
            .Where(r => r.Status == RentalStatuses.Confirmed && r.ReturnAt >= today && r.ReturnAt < sevenDays)
            .OrderBy(r => r.ReturnAt).ThenBy(r => r.Number).Take(8)
            .Select(r => new { r.Id, r.Number, r.VehicleId, r.VehicleName, r.VehiclePlate, r.ReturnAt })
            .ToListAsync(ct);
        return Array.AsReadOnly(rows.Select(r => new DashboardReturnItem(r.Id, r.Number, r.VehicleId,
            r.VehicleName, r.VehiclePlate, DateOnly.FromDateTime(r.ReturnAt))).ToArray());
    }
}

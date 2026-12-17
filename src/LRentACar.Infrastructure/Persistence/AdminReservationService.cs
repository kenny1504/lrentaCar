using System.Data;
using System.Globalization;
using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class AdminReservationService(IDbContextFactory<RentalsDbContext> contextFactory) : IAdminReservationService
{
    public async Task<ReservationListPage> GetReservationsAsync(ReservationListFilter? filter = null, CancellationToken ct = default)
    {
        filter ??= new ReservationListFilter();
        var search = filter.Search?.Trim() ?? string.Empty;
        if (search.Length > ReservationListFilter.MaximumSearchLength)
            throw new CatalogValidationException(ReservationMessageText.Get("AdminSearchTooLong", ReservationListFilter.MaximumSearchLength));
        var status = filter.Status?.Trim();
        if (!string.IsNullOrEmpty(status) && !ReservationStatuses.IsValid(status))
            throw new CatalogValidationException(RentalManagementText.Get("StatusInvalid"));

        await using var db = await contextFactory.CreateDbContextAsync(ct);
        // Keep the count and selected page consistent while another circuit records a reservation.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var query = Filter(db.Reservations.AsNoTracking(), search);
        if (!string.IsNullOrEmpty(status)) query = query.Where(r => r.Status == status);
        var totalCount = await query.CountAsync(ct);
        var totalPages = totalCount == 0 ? 1 : (totalCount - 1) / ReservationListFilter.ResultsPerPage + 1;
        var page = Math.Clamp(filter.Page, 1, totalPages);
        var skip = checked((page - 1) * ReservationListFilter.ResultsPerPage);
        var rows = await query.OrderByDescending(r => r.CreatedAtUtc).ThenByDescending(r => r.Id)
            .Skip(skip).Take(ReservationListFilter.ResultsPerPage)
            .Select(r => new
            {
                r.Id, r.CreatedAtUtc, r.Status, r.VehicleName, r.PickupAt, r.ReturnAt, r.Currency, r.Total,
                r.CustomerFirstName, r.CustomerLastName, r.CustomerMobilePhone,
                RentalId = db.RentalServices.Where(s => s.ReservationId == r.Id).Select(s => (Guid?)s.Id).FirstOrDefault()
            }).ToListAsync(ct);
        await transaction.CommitAsync(ct);
        var items = rows.Select(r => new ReservationListItem(
            r.Id, ReservationSnapshots.Number(r.Id), r.CreatedAtUtc, r.Status, r.VehicleName,
            DateOnly.FromDateTime(r.PickupAt), DateOnly.FromDateTime(r.ReturnAt), r.Currency, r.Total,
            ReservationSnapshots.CustomerName(r.CustomerFirstName, r.CustomerLastName), r.CustomerMobilePhone, r.RentalId)).ToArray();
        return new ReservationListPage(items, totalCount, page, ReservationListFilter.ResultsPerPage);
    }

    public async Task<AdminReservationDetail?> GetReservationAsync(long id, CancellationToken ct = default)
    {
        if (id <= 0) return null;
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var reservation = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, ct);
        var rentalId = await db.RentalServices.AsNoTracking().Where(r => r.ReservationId == id).Select(r => (Guid?)r.Id).SingleOrDefaultAsync(ct);
        return reservation is null ? null : new AdminReservationDetail(
            reservation.Id, ReservationSnapshots.Number(reservation.Id), reservation.CreatedAtUtc, reservation.Status,
            ReservationSnapshots.Quote(reservation), ReservationSnapshots.Customer(reservation), reservation.WhatsAppNumber,
            reservation.ReviewedAtUtc, rentalId);
    }

    public async Task MarkReviewedAsync(long id, CancellationToken ct = default)
    {
        if (id <= 0) return;
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var now = DateTime.UtcNow;
        await db.Reservations.Where(r => r.Id == id && r.Status == ReservationStatuses.Registered)
            .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.Status, ReservationStatuses.Reviewed)
                .SetProperty(r => r.ReviewedAtUtc, now), ct);
    }

    public async Task CancelReservationAsync(long id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var now = DateTime.UtcNow;
        var count = await db.Reservations.Where(r => r.Id == id
                && (r.Status == ReservationStatuses.Registered || r.Status == ReservationStatuses.Reviewed))
            .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.Status, ReservationStatuses.Cancelled)
                .SetProperty(r => r.CancelledAtUtc, now), ct);
        if (count > 0 || await db.Reservations.AnyAsync(r => r.Id == id && r.Status == ReservationStatuses.Cancelled, ct)) return;
        throw new CatalogValidationException(RentalManagementText.Get("ReservationCannotCancel"));
    }

    private static IQueryable<Reservation> Filter(IQueryable<Reservation> query, string search)
    {
        if (search.Length == 0) return query;
        var number = search.StartsWith("LR-", StringComparison.OrdinalIgnoreCase) ? search[3..] : search;
        var matchingId = long.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out var id) && id > 0 ? id : 0;
        var phoneSearch = search.All(c => char.IsAsciiDigit(c) || c is '+' or '-' or ' ' or '(' or ')' or '.')
            ? new string(search.Where(char.IsAsciiDigit).ToArray()) : string.Empty;
        return query.Where(r => r.Id == matchingId || r.VehicleName.Contains(search)
            || (r.CustomerFirstName + " " + r.CustomerLastName).Contains(search)
            || r.CustomerMobilePhone.Contains(search)
            || (phoneSearch != string.Empty && r.CustomerMobilePhone
                .Replace(" ", "").Replace("+", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace(".", "")
                .Contains(phoneSearch)));
    }
}

namespace LRentACar.Core;

public sealed class ReservationListFilter
{
    public const int MaximumSearchLength = 120;
    public const int ResultsPerPage = 25;
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
}

public sealed record ReservationListItem(
    long Id, string ReservationNumber, DateTime CreatedAtUtc, string Status,
    string VehicleName, DateOnly PickupDate, DateOnly ReturnDate, string Currency,
    decimal Total, string CustomerName, string MobilePhone, Guid? RentalId = null);

public sealed record ReservationListPage(
    IReadOnlyList<ReservationListItem> Items, int TotalCount, int PageNumber, int PageSize)
{
    public int TotalPages => TotalCount == 0 ? 1 : (TotalCount - 1) / PageSize + 1;
}

public sealed record AdminReservationDetail(
    long Id, string ReservationNumber, DateTime CreatedAtUtc, string Status,
    ReservationQuote Quote, ReservationCustomer Customer, string BusinessWhatsAppNumber,
    DateTime? ReviewedAtUtc = null, Guid? RentalId = null);

public interface IAdminReservationService
{
    Task<ReservationListPage> GetReservationsAsync(ReservationListFilter? filter = null, CancellationToken ct = default);
    Task<AdminReservationDetail?> GetReservationAsync(long id, CancellationToken ct = default);
    Task MarkReviewedAsync(long id, CancellationToken ct = default);
    Task CancelReservationAsync(long id, CancellationToken ct = default);
}

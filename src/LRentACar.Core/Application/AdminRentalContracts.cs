namespace LRentACar.Core;

public sealed class RentalListFilter
{
    public const int ResultsPerPage = 25;
    public string? Search { get; set; }
    public string? Status { get; set; }
    public Guid? CustomerId { get; set; }
    public int Page { get; set; } = 1;
}

public sealed record RentalListItem(Guid Id, string Number, string Status, DateTime CreatedAtUtc, string CustomerName,
    string VehicleName, DateOnly PickupDate, DateOnly ReturnDate, string Currency, decimal Total, long? ReservationId,
    string? VehiclePlate = null);
public sealed record RentalListPage(IReadOnlyList<RentalListItem> Items, int TotalCount, int PageNumber, int PageSize)
{
    public int TotalPages => TotalCount == 0 ? 1 : (TotalCount - 1) / PageSize + 1;
}

public sealed record RentalCustomerSnapshot(string FirstName, string LastName, string Email, string MobilePhone,
    string Address, string City, string IdentityDocumentType, string IdentityDocumentNumber, string LicenseNumber,
    string LicenseCountry, DateOnly? LicenseExpiresOn, DateOnly? BirthDate, string EmergencyContactName, string EmergencyContactPhone);
public sealed record RentalDocumentSnapshot(Guid Id, CustomerDocumentKind Kind, DateTimeOffset UploadedAtUtc);
public sealed record RentalDetail(Guid Id, string Number, string Status, DateTime CreatedAtUtc, DateTime UpdatedAtUtc,
    long? ReservationId, Guid CustomerId, ReservationQuote Quote, RentalCustomerSnapshot Customer,
    IReadOnlyList<RentalDocumentSnapshot> Documents, string Notes, byte[] RowVersion,
    IReadOnlyList<RentalAdditionalCharge>? AdditionalCharges = null, Guid? VehicleUnitId = null, string? VehiclePlate = null,
    int? HandoverOdometerKm = null, int? HandoverFuelPercent = null)
{
    public IReadOnlyList<RentalAdditionalCharge> AdditionalCharges { get; init; } = Array.AsReadOnly(AdditionalCharges?.ToArray() ?? []);
    public decimal AdditionalChargesTotal => RentalAdditionalCharges.Total(AdditionalCharges);
    public decimal ServiceTotal => Quote.Total + AdditionalChargesTotal;
    public ReservationPaymentTotals PaymentTotals => ReservationPaymentTotals.Calculate(Quote.Currency, ServiceTotal, Quote.DepositUsd);
}
public sealed record RentalSubmission(Guid SubmissionId, Guid CustomerId, long? ReservationId, ReservationSelection Selection,
    decimal ExpectedUnitPrice, decimal ExpectedTotal, decimal? ExpectedDepositUsd, bool? ExpectedInsuranceIncluded, string Notes,
    IReadOnlyList<RentalAdditionalCharge>? AdditionalCharges = null, Guid? VehicleUnitId = null,
    int? HandoverOdometerKm = null, int? HandoverFuelPercent = null);

public sealed record RentalVehicleUnitOption(Guid Id, string Plate);

public static class ReservationRentalConversion
{
    public static string? GetDateErrorMessage(ReservationQuote quote)
    {
        var pickup = DateOnly.FromDateTime(quote.PickupAt);
        var returned = DateOnly.FromDateTime(quote.ReturnAt);
        if (pickup == DateOnly.MinValue || returned <= pickup)
            return RentalManagementText.Get("ReservationDatesInvalid");
        var today = BusinessCalendar.Today;
        return pickup < today ? RentalManagementText.Get("ReservationPickupDatePast", pickup, today) : null;
    }
}

public interface IAdminRentalService
{
    Task<RentalListPage> GetRentalsAsync(RentalListFilter? filter = null, CancellationToken ct = default);
    Task<RentalDetail?> GetRentalAsync(Guid id, CancellationToken ct = default);
    Task<ReservationQuote> GetQuoteAsync(ReservationSelection selection, long? reservationId = null, CancellationToken ct = default);
    Task<IReadOnlyList<RentalVehicleUnitOption>> GetAvailableVehicleUnitsAsync(Guid vehicleId, DateOnly pickupDate,
        DateOnly returnDate, CancellationToken ct = default);
    Task<Guid> CreateRentalAsync(RentalSubmission submission, CancellationToken ct = default);
    Task UpdateAdditionalChargesAsync(Guid id, IReadOnlyList<RentalAdditionalCharge> charges, byte[] rowVersion, CancellationToken ct = default);
    Task ChangeStatusAsync(Guid id, string status, byte[] rowVersion, CancellationToken ct = default);
}

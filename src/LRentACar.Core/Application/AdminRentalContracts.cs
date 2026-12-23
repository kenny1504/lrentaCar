using System.Text.Json.Serialization;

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
    int? HandoverOdometerKm = null, int? HandoverFuelPercent = null, IReadOnlyList<RentalDiscount>? Discounts = null)
{
    public IReadOnlyList<RentalAdditionalCharge> AdditionalCharges { get; init; } = Array.AsReadOnly(AdditionalCharges?.ToArray() ?? []);
    public IReadOnlyList<RentalDiscount> Discounts { get; init; } = Array.AsReadOnly(Discounts?.ToArray() ?? []);
    public decimal AdditionalChargesTotal => RentalAdditionalCharges.Total(AdditionalCharges);
    public decimal DiscountsTotal => RentalDiscounts.Total(Discounts);
    public decimal ServiceTotal => RentalDiscounts.ServiceTotal(Quote, AdditionalCharges, Discounts);
    public ReservationPaymentTotals PaymentTotals => ReservationPaymentTotals.Calculate(Quote.Currency, ServiceTotal, Quote.DepositUsd);
}
public sealed record RentalSubmission(Guid SubmissionId, Guid CustomerId, long? ReservationId, ReservationSelection Selection,
    decimal ExpectedUnitPrice, decimal ExpectedTotal, decimal? ExpectedDepositUsd, bool? ExpectedInsuranceIncluded, string Notes,
    IReadOnlyList<RentalAdditionalCharge>? AdditionalCharges = null, Guid? VehicleUnitId = null,
    int? HandoverOdometerKm = null, int? HandoverFuelPercent = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool RefreshCustomerSnapshot = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RentalDiscount>? Discounts = null);

public sealed record RentalVehicleUnitOption(Guid Id, string Plate);

public static class RentalEditing
{
    public static bool CanEdit(string status) => status is RentalStatuses.Confirmed or RentalStatuses.Cancelled;

    public static CustomerEditor CustomerEditor(RentalCustomerSnapshot snapshot) => new()
    {
        FirstName = snapshot.FirstName, LastName = snapshot.LastName, Email = snapshot.Email,
        MobilePhone = snapshot.MobilePhone, Address = snapshot.Address, City = snapshot.City,
        IdentityDocumentType = snapshot.IdentityDocumentType, IdentityDocumentNumber = snapshot.IdentityDocumentNumber,
        LicenseNumber = snapshot.LicenseNumber, LicenseCountry = snapshot.LicenseCountry,
        LicenseExpiresOn = snapshot.LicenseExpiresOn, BirthDate = snapshot.BirthDate,
        EmergencyContactName = snapshot.EmergencyContactName, EmergencyContactPhone = snapshot.EmergencyContactPhone
    };

    public static void ValidateDates(DateOnly originalPickup, DateOnly pickup, DateOnly returned)
    {
        if (pickup == DateOnly.MinValue || returned <= pickup)
            throw new CatalogValidationException(RentalManagementText.Get("RentalDatesInvalid"));
        if (pickup < BusinessCalendar.Today && pickup != originalPickup)
            throw new CatalogValidationException(RentalManagementText.Get("PickupDatePast"));
    }

    public static bool UsesStoredPricing(ReservationQuote quote, ReservationSelection selection) =>
        quote.VehicleId == selection.VehicleId
        && string.Equals(quote.Currency, selection.Currency?.Trim(), StringComparison.OrdinalIgnoreCase)
        && string.Equals(quote.Period, selection.Period?.Trim(), StringComparison.OrdinalIgnoreCase);

    public static ReservationQuote WithDates(ReservationQuote quote, ReservationSelection selection)
    {
        ValidateDates(DateOnly.FromDateTime(quote.PickupAt), selection.PickupDate, selection.ReturnDate);
        if (DateOnly.FromDateTime(quote.PickupAt) == selection.PickupDate
            && DateOnly.FromDateTime(quote.ReturnAt) == selection.ReturnDate) return quote;
        var days = selection.ReturnDate.DayNumber - selection.PickupDate.DayNumber;
        if (quote.MinimumRentalDays is { } minimum && days < minimum)
            throw new CatalogValidationException(RentalManagementText.Get("RentalMinimumDays", minimum));
        var units = quote.Period == "hour" ? checked(days * 24) : days;
        var total = decimal.Round(quote.UnitPrice * units, 2, MidpointRounding.AwayFromZero);
        if (total > 9999999999999999.99m)
            throw new CatalogValidationException(RentalManagementText.Get("AmountTooLarge"));
        return quote with
        {
            PickupAt = selection.PickupDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
            ReturnAt = selection.ReturnDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified),
            RentalUnits = units, Total = total
        };
    }
}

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
    Task<ReservationQuote> GetEditQuoteAsync(Guid id, ReservationSelection selection, CancellationToken ct = default);
    Task<IReadOnlyList<RentalVehicleUnitOption>> GetAvailableVehicleUnitsAsync(Guid vehicleId, DateOnly pickupDate,
        DateOnly returnDate, CancellationToken ct = default);
    Task<IReadOnlyList<RentalVehicleUnitOption>> GetAvailableVehicleUnitsForEditAsync(Guid id, Guid vehicleId,
        DateOnly pickupDate, DateOnly returnDate, CancellationToken ct = default);
    Task<Guid> CreateRentalAsync(RentalSubmission submission, CancellationToken ct = default);
    Task UpdateRentalAsync(Guid id, RentalSubmission submission, byte[] rowVersion, CancellationToken ct = default);
    Task UpdateAdditionalChargesAsync(Guid id, IReadOnlyList<RentalAdditionalCharge> charges, byte[] rowVersion, CancellationToken ct = default);
    Task UpdateDiscountsAsync(Guid id, IReadOnlyList<RentalDiscount> discounts, byte[] rowVersion, CancellationToken ct = default);
    Task ChangeStatusAsync(Guid id, string status, byte[] rowVersion, CancellationToken ct = default);
}

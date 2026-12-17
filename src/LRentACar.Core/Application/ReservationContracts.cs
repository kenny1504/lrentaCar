using System.ComponentModel.DataAnnotations;

namespace LRentACar.Core;

public sealed class ReservationSelection
{
    public const int MaximumAddressLength = 500;

    public Guid VehicleId { get; set; }
    public string PickupPlaceCode { get; set; } = ReservationPlaces.LocalCode;
    public string ReturnPlaceCode { get; set; } = ReservationPlaces.LocalCode;
    [StringLength(MaximumAddressLength)]
    public string PickupAddress { get; set; } = string.Empty;
    [StringLength(MaximumAddressLength)]
    public string ReturnAddress { get; set; } = string.Empty;
    public DateOnly PickupDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public string Currency { get; set; } = "USD";
    public string Period { get; set; } = "day";
}

public sealed class ReservationCustomer : IValidatableObject
{
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Los apellidos admiten hasta 100 caracteres.")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ReservationCustomerText), ErrorMessageResourceName = nameof(ReservationCustomerText.WhatsAppRequired)), StringLength(40)]
    public string MobilePhone { get; set; } = string.Empty;

    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [StringLength(120)]
    public string City { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Las notas admiten hasta 2000 caracteres.")]
    public string Notes { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Email) && !new EmailAddressAttribute().IsValid(Email.Trim()))
            yield return new ValidationResult(ReservationCustomerText.EmailInvalid, [nameof(Email)]);

        var phone = MobilePhone?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(phone)) yield break;
        var phoneParts = PhoneNumbers.Split(phone);
        if (!PhoneNumbers.IsPossible(phoneParts.Country, phoneParts.NationalNumber))
            yield return new ValidationResult(ReservationCustomerText.WhatsAppInvalid, [nameof(MobilePhone)]);
    }
}

public sealed record ReservationQuote(
    Guid VehicleId, string VehicleName, string VehicleSlug, string? VehiclePhotoPath,
    string PickupPlaceCode, Guid? PickupLocationId, string PickupLocationName, string PickupLocationAddress,
    string ReturnPlaceCode, Guid? ReturnLocationId, string ReturnLocationName, string ReturnLocationAddress,
    DateTime PickupAt, DateTime ReturnAt, string TimeZoneId,
    string Currency, string Period, int RentalUnits, int? MinimumRentalDays,
    decimal UnitPrice, decimal Total, decimal? DepositUsd = null, bool? InsuranceIncluded = null)
{
    public ReservationPaymentTotals PaymentTotals => ReservationPaymentTotals.Calculate(Currency, Total, DepositUsd);
}

public sealed record ReservationSubmission(
    Guid SubmissionId, ReservationSelection Selection, ReservationCustomer Customer,
    decimal ExpectedUnitPrice, decimal ExpectedTotal, decimal? ExpectedDepositUsd = null, bool? ExpectedInsuranceIncluded = null);

public sealed record ReservationReceipt(
    string ReservationNumber, ReservationQuote Quote, string CustomerName, string WhatsAppUrl);

public interface IReservationService
{
    Task<ReservationQuote> QuoteAsync(ReservationSelection selection, CancellationToken ct = default);
    Task<ReservationReceipt> CreateAsync(ReservationSubmission submission, CancellationToken ct = default);
}

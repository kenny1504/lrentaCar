using System.ComponentModel.DataAnnotations;

namespace LRentACar.Core;

public sealed class CustomerEditor : IValidatableObject
{
    public Guid Id { get; set; }
    [Required(ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.Required))]
    [StringLength(100, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string FirstName { get; set; } = string.Empty;
    [Required(ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.Required))]
    [StringLength(100, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string LastName { get; set; } = string.Empty;
    [StringLength(254, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.Required))]
    [StringLength(40, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string MobilePhone { get; set; } = string.Empty;
    [StringLength(500, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string Address { get; set; } = string.Empty;
    [StringLength(120, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string City { get; set; } = string.Empty;
    public string IdentityDocumentType { get; set; } = "NationalId";
    [StringLength(80, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string IdentityDocumentNumber { get; set; } = string.Empty;
    [StringLength(80, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string LicenseNumber { get; set; } = string.Empty;
    [StringLength(120, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string LicenseCountry { get; set; } = string.Empty;
    public DateOnly? LicenseExpiresOn { get; set; }
    public DateOnly? BirthDate { get; set; }
    [StringLength(200, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string EmergencyContactName { get; set; } = string.Empty;
    [StringLength(40, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string EmergencyContactPhone { get; set; } = string.Empty;
    [StringLength(2000, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.TooLong))]
    public string Notes { get; set; } = string.Empty;
    public byte[] RowVersion { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IdentityDocumentType is not ("NationalId" or "Passport"))
            yield return new ValidationResult(RentalManagementText.Get("IdentityTypeInvalid"), [nameof(IdentityDocumentType)]);
        if (!string.IsNullOrWhiteSpace(IdentityDocumentNumber) && !IdentityDocumentNumber.Any(char.IsLetterOrDigit))
            yield return new ValidationResult(RentalManagementText.Get("IdentityNumberInvalid"), [nameof(IdentityDocumentNumber)]);
        if (!string.IsNullOrWhiteSpace(LicenseNumber) && !LicenseNumber.Any(char.IsLetterOrDigit))
            yield return new ValidationResult(RentalManagementText.Get("LicenseNumberInvalid"), [nameof(LicenseNumber)]);
        if (!string.IsNullOrWhiteSpace(Email) && !new EmailAddressAttribute().IsValid(Email.Trim()))
            yield return new ValidationResult(ReservationCustomerText.EmailInvalid, [nameof(Email)]);
        if (!string.IsNullOrWhiteSpace(MobilePhone))
        {
            var parts = PhoneNumbers.Split(MobilePhone.Trim());
            if (!PhoneNumbers.IsPossible(parts.Country, parts.NationalNumber))
                yield return new ValidationResult(ReservationCustomerText.WhatsAppInvalid, [nameof(MobilePhone)]);
        }
        if (!string.IsNullOrWhiteSpace(EmergencyContactPhone))
        {
            var parts = PhoneNumbers.Split(EmergencyContactPhone.Trim());
            if (!PhoneNumbers.IsPossible(parts.Country, parts.NationalNumber))
                yield return new ValidationResult(RentalManagementText.Get("EmergencyPhoneInvalid"), [nameof(EmergencyContactPhone)]);
        }
        if (BirthDate is { } birth && birth >= BusinessCalendar.Today)
            yield return new ValidationResult(RentalManagementText.Get("BirthDateInvalid"), [nameof(BirthDate)]);
    }
}

public static class CustomerRentalReadiness
{
    public static string? GetErrorMessage(CustomerEditor customer, bool hasLicensePhoto, DateOnly returnDate)
    {
        ArgumentNullException.ThrowIfNull(customer);
        var messages = new List<string>();
        var missingFields = MissingFieldKeys(customer);
        if (missingFields.Count > 0)
            messages.Add(RentalManagementText.Get("CustomerMissingFields", string.Join(", ",
                missingFields.Select(key => RentalManagementText.Get(key)))));
        if (customer.LicenseExpiresOn is { } expiry && expiry < returnDate)
            messages.Add(RentalManagementText.Get("LicenseExpiresBeforeReturn"));
        if (!hasLicensePhoto) messages.Add(RentalManagementText.Get("LicensePhotoRequired"));
        return messages.Count == 0 ? null : string.Join(" ", messages);
    }

    private static List<string> MissingFieldKeys(CustomerEditor customer)
    {
        var required = new (string Key, string? Value)[]
        {
            (nameof(CustomerEditor.FirstName), customer.FirstName),
            (nameof(CustomerEditor.LastName), customer.LastName),
            (nameof(CustomerEditor.MobilePhone), customer.MobilePhone),
            (nameof(CustomerEditor.IdentityDocumentNumber), customer.IdentityDocumentNumber),
            (nameof(CustomerEditor.Address), customer.Address),
            (nameof(CustomerEditor.City), customer.City),
            (nameof(CustomerEditor.LicenseNumber), customer.LicenseNumber),
            (nameof(CustomerEditor.LicenseCountry), customer.LicenseCountry)
        };
        var missing = required.Where(field => string.IsNullOrWhiteSpace(field.Value))
            .Select(field => "CustomerField" + field.Key).ToList();
        if (customer.LicenseExpiresOn is null) missing.Add("CustomerFieldLicenseExpiresOn");
        return missing;
    }
}

public sealed class CustomerListFilter
{
    public const int ResultsPerPage = 25;
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
}

public sealed record CustomerListItem(Guid Id, string Name, string MobilePhone, string IdentityDocumentNumber, string LicenseNumber, string City);
public sealed record CustomerListPage(IReadOnlyList<CustomerListItem> Items, int TotalCount, int PageNumber, int PageSize)
{
    public int TotalPages => TotalCount == 0 ? 1 : (TotalCount - 1) / PageSize + 1;
}
public sealed record CustomerDetail(CustomerEditor Customer, IReadOnlyList<CustomerDocument> Documents, IReadOnlyList<RentalListItem> Rentals);

public interface ICustomerService
{
    Task<CustomerListPage> GetCustomersAsync(CustomerListFilter? filter = null, CancellationToken ct = default);
    Task<CustomerDetail?> GetCustomerAsync(Guid id, CancellationToken ct = default);
    Task<Guid?> FindReservationCustomerAsync(ReservationCustomer customer, CancellationToken ct = default);
    Task<Guid> SaveCustomerAsync(CustomerEditor customer, CancellationToken ct = default);
}

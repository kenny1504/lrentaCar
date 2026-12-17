namespace LRentACar.Core;

public sealed class Customer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MobilePhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string IdentityDocumentType { get; set; } = "NationalId";
    public string IdentityDocumentNumber { get; set; } = string.Empty;
    public string? NormalizedIdentityDocument { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseCountry { get; set; } = string.Empty;
    public DateOnly? LicenseExpiresOn { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public byte[] RowVersion { get; set; } = [];
}

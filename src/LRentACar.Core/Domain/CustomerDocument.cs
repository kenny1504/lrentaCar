namespace LRentACar.Core;

public enum CustomerDocumentKind
{
    IdentityFront = 0,
    IdentityBack = 1,
    LicenseFront = 2,
    LicenseBack = 3
}

// Documents are immutable versions. Storage keys never leave the administrative service boundary.
public sealed class CustomerDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public CustomerDocumentKind Kind { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Length { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

namespace LRentACar.Core;

// Private, temporary evidence. Storage keys never leave the administrative service boundary.
public sealed class RentalEvidencePhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RentalId { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Length { get; set; }
    public DateTime UploadedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}

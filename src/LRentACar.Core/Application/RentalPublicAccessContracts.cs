using System.Globalization;

namespace LRentACar.Core;

// A bearer link grants read-only access to one rental. It never exposes a database identifier.
public interface IRentalPublicLinkService
{
    string CreateUrl(Guid rentalId);
    string CreatePath(Guid rentalId);
    bool TryResolveId(string? token, out Guid rentalId);
}

public sealed record PublicRentalImage(Guid Id, DateTime UploadedAtUtc, DateTime ExpiresAtUtc);

// Only the customer-facing document and this rental's unexpired handover images cross the public boundary.
// Do not add RentalDetail, customer documents, storage paths, internal notes or concurrency metadata here.
public sealed record PublicRentalData(
    RentalDocumentPresentation Presentation,
    string Status,
    IReadOnlyList<PublicRentalImage> Images);

public interface IRentalPublicAccessService
{
    Task<PublicRentalData?> GetAsync(string? token, CultureInfo culture, CancellationToken ct = default);
    Task<PublicRentalImageFile?> GetImageAsync(string? token, Guid photoId, CancellationToken ct = default);
}

// Owns the opened stream without exposing its private storage key or a file-system path.
public sealed class PublicRentalImageFile(Stream content, string contentType, long length) : IAsyncDisposable
{
    public Stream Content { get; } = content;
    public string ContentType { get; } = contentType;
    public long Length { get; } = length;
    public ValueTask DisposeAsync() => Content.DisposeAsync();
}

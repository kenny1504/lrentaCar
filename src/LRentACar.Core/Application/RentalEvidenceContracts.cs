namespace LRentACar.Core;

public static class RentalEvidenceLimits
{
    public const long MaximumFileSizeBytes = 20 * 1024 * 1024;
    public const int MaximumPhotos = 4;
}

public sealed record RentalEvidenceInfo(Guid Id, Guid RentalId, string ContentType, long Length,
    DateTime UploadedAtUtc, DateTime ExpiresAtUtc);

public interface IRentalEvidenceService
{
    long MaximumFileSizeBytes { get; }
    int MaximumPhotos { get; }
    Task<IReadOnlyList<RentalEvidenceInfo>> ListAsync(Guid rentalId, CancellationToken ct = default);
    Task<RentalEvidenceInfo> UploadAsync(Guid rentalId, Stream content, string contentType, long length,
        Guid? uploadId = null, CancellationToken ct = default);
    Task<RentalEvidenceFile?> OpenReadAsync(Guid rentalId, Guid photoId, CancellationToken ct = default);
    Task DeleteAsync(Guid rentalId, Guid photoId, CancellationToken ct = default);
}

public sealed class RentalEvidenceFile(Stream content, string contentType, string fileName, long length) : IAsyncDisposable
{
    public Stream Content { get; } = content;
    public string ContentType { get; } = contentType;
    public string FileName { get; } = fileName;
    public long Length { get; } = length;
    public ValueTask DisposeAsync() => Content.DisposeAsync();
}

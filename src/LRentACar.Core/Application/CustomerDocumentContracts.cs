namespace LRentACar.Core;

public sealed record CustomerDocumentInfo(
    Guid Id, Guid CustomerId, CustomerDocumentKind Kind,
    string ContentType, long Length, DateTimeOffset UploadedAtUtc);

// This interface is exposed only through authenticated administrative screens and endpoints.
public interface ICustomerDocumentService
{
    long MaximumFileSizeBytes { get; }
    Task<IReadOnlyList<CustomerDocumentInfo>> ListAsync(Guid customerId, CancellationToken ct = default);
    Task<CustomerDocumentInfo> UploadAsync(Guid customerId, CustomerDocumentKind kind, Stream content,
        string contentType, long length, CancellationToken ct = default);
    Task<CustomerDocumentFile?> OpenReadAsync(Guid documentId, CancellationToken ct = default);
}

public sealed class CustomerDocumentFile(Stream content, string contentType, string fileName, long length, IDisposable? lifetime = null) : IAsyncDisposable
{
    public Stream Content { get; } = content;
    public string ContentType { get; } = contentType;
    public string FileName { get; } = fileName;
    public long Length { get; } = length;

    public async ValueTask DisposeAsync()
    {
        try { await Content.DisposeAsync(); }
        finally { lifetime?.Dispose(); }
    }
}

using LRentACar.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

public static class CustomerDocumentRegistration
{
    public static IServiceCollection AddCustomerDocuments(this IServiceCollection services)
    {
        services.AddScoped<ICustomerDocumentService, CustomerDocumentService>();
        return services;
    }
}

public sealed class CustomerDocumentService : ICustomerDocumentService
{
    private readonly IDbContextFactory<RentalsDbContext> _contexts;
    private readonly ILogger<CustomerDocumentService> _logger;
    private readonly string _directory;
    public long MaximumFileSizeBytes => 8 * 1024 * 1024;

    public CustomerDocumentService(IDbContextFactory<RentalsDbContext> contexts, IConfiguration configuration,
        IHostEnvironment environment, ILogger<CustomerDocumentService> logger)
    {
        _contexts = contexts;
        _logger = logger;
        var configured = configuration["CustomerDocuments:Directory"];
        var dataDirectory = configuration["Data:Directory"];
        _directory = Path.GetFullPath(string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(string.IsNullOrWhiteSpace(dataDirectory) ? "App_Data" : dataDirectory, "customer-documents")
            : configured, environment.ContentRootPath);
        var publicDirectory = Path.GetFullPath("wwwroot", environment.ContentRootPath);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (string.Equals(_directory, publicDirectory, comparison) ||
            _directory.StartsWith(publicDirectory + Path.DirectorySeparatorChar, comparison))
            throw Validation("PublicDirectoryRejected");
    }

    public async Task<IReadOnlyList<CustomerDocumentInfo>> ListAsync(Guid customerId, CancellationToken ct = default)
    {
        await using var db = await _contexts.CreateDbContextAsync(ct);
        return await db.CustomerDocuments.AsNoTracking().Where(document => document.CustomerId == customerId)
            .OrderByDescending(document => document.UploadedAtUtc)
            .Select(document => new CustomerDocumentInfo(document.Id, document.CustomerId, document.Kind,
                document.ContentType, document.Length, document.UploadedAtUtc)).ToListAsync(ct);
    }

    public async Task<CustomerDocumentInfo> UploadAsync(Guid customerId, CustomerDocumentKind kind, Stream content,
        string contentType, long length, CancellationToken ct = default)
    {
        if (!Enum.IsDefined(kind)) throw Validation("InvalidKind");
        var extension = Extension(contentType);
        if (extension is null) throw Validation("InvalidFormat");
        if (length <= 0 || length > MaximumFileSizeBytes) throw Validation("FileTooLarge");
        await using var db = await _contexts.CreateDbContextAsync(ct);
        if (!await db.Customers.AnyAsync(customer => customer.Id == customerId, ct)) throw Validation("CustomerMissing");
        await using var image = await ReadValidatedImageAsync(content, contentType, length, ct);
        var document = new CustomerDocument
        {
            CustomerId = customerId, Kind = kind, ContentType = contentType,
            Length = image.Length, UploadedAtUtc = DateTimeOffset.UtcNow
        };
        document.StorageKey = $"{document.Id:N}{extension}";
        try
        {
            if (OperatingSystem.IsWindows()) Directory.CreateDirectory(_directory);
            else Directory.CreateDirectory(_directory, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            var options = new FileStreamOptions
            {
                Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None,
                Options = FileOptions.Asynchronous, BufferSize = 81920
            };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            await using var destination = new FileStream(DocumentPath(document.StorageKey), options);
            await image.CopyToAsync(destination, ct);
            await destination.FlushAsync(ct);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw StorageFailed(exception);
        }
        db.CustomerDocuments.Add(document);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException exception)
        {
            // Preserve every file, including an unlinked file after a failed DB save. Never overwrite or remove versions.
            _logger.LogError("No se pudieron guardar los metadatos de un documento privado. El archivo se conservó sin sobrescritura.");
            throw new CatalogValidationException(CustomerDocumentText.Get("MetadataSaveFailed"), exception);
        }
        return ToInfo(document);
    }

    public async Task<CustomerDocumentFile?> OpenReadAsync(Guid documentId, CancellationToken ct = default)
    {
        await using var db = await _contexts.CreateDbContextAsync(ct);
        var document = await db.CustomerDocuments.AsNoTracking().SingleOrDefaultAsync(value => value.Id == documentId, ct);
        if (document is null) return null;
        var extension = Extension(document.ContentType);
        if (extension is null || document.StorageKey != $"{document.Id:N}{extension}" || document.Length is <= 0 or > 8 * 1024 * 1024)
            throw Validation("InvalidStoredDocument");
        FileStream source;
        try
        {
            source = new FileStream(DocumentPath(document.StorageKey), FileMode.Open, FileAccess.Read,
                FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException) { return null; }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { throw StorageFailed(exception); }
        if (source.Length != document.Length)
        {
            await source.DisposeAsync();
            throw Validation("InvalidStoredDocument");
        }
        return new CustomerDocumentFile(source, document.ContentType,
            $"{document.Kind}-{document.Id:N}{extension}", document.Length);
    }

    private async Task<MemoryStream> ReadValidatedImageAsync(Stream content, string contentType, long length, CancellationToken ct)
    {
        var image = new MemoryStream((int)length);
        try
        {
            var buffer = new byte[81920];
            int read;
            while ((read = await content.ReadAsync(buffer, ct)) != 0)
            {
                if (image.Length + read > MaximumFileSizeBytes) throw Validation("FileTooLarge");
                await image.WriteAsync(buffer.AsMemory(0, read), ct);
            }
            if (image.Length != length || !MatchesSignature(image.GetBuffer().AsSpan(0, (int)image.Length), contentType))
                throw Validation("InvalidContent");
            image.Position = 0;
            return image;
        }
        catch { await image.DisposeAsync(); throw; }
    }

    private string DocumentPath(string key)
    {
        // Only server-generated GUID file names are accepted, including for rows restored from a backup.
        var extension = Path.GetExtension(key);
        if (extension is not (".jpg" or ".png") || key.Length != 32 + extension.Length ||
            !Guid.TryParseExact(key[..32], "N", out _)) throw Validation("InvalidStoredDocument");
        return Path.Combine(_directory, key);
    }

    private static string? Extension(string contentType) => contentType switch
    {
        "image/jpeg" => ".jpg", "image/png" => ".png", _ => null
    };

    private static bool MatchesSignature(ReadOnlySpan<byte> content, string contentType) => contentType switch
    {
        "image/jpeg" => content.Length >= 32 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF && content[^2] == 0xFF && content[^1] == 0xD9,
        "image/png" => content.Length >= 45 && content[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) &&
            content[12..16].SequenceEqual("IHDR"u8) && content[^8..^4].SequenceEqual("IEND"u8),
        _ => false
    };

    private CatalogValidationException StorageFailed(Exception exception)
    {
        // Avoid paths, original file names, customer data and exception messages in logs.
        _logger.LogError("Falló el almacenamiento privado de documentos. Tipo {ErrorType}.", exception.GetType().Name);
        return new CatalogValidationException(CustomerDocumentText.Get("StorageFailed"), exception);
    }

    private static CatalogValidationException Validation(string key) => new(CustomerDocumentText.Get(key));
    private static CustomerDocumentInfo ToInfo(CustomerDocument document) =>
        new(document.Id, document.CustomerId, document.Kind, document.ContentType, document.Length, document.UploadedAtUtc);
}

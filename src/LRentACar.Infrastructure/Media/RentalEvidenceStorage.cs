using System.Buffers.Binary;
using LRentACar.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

internal sealed class RentalEvidenceStorage
{
    public const long MaximumBytes = RentalEvidenceLimits.MaximumFileSizeBytes;
    private const string FilePrefix = "evidence-";
    private readonly string _directory;
    private readonly ILogger<RentalEvidenceStorage> _logger;

    public RentalEvidenceStorage(IConfiguration configuration, IHostEnvironment environment,
        ILogger<RentalEvidenceStorage> logger)
    {
        _logger = logger;
        var configured = configuration["RentalEvidence:Directory"];
        var dataDirectory = configuration["Data:Directory"];
        _directory = Path.GetFullPath(string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(string.IsNullOrWhiteSpace(dataDirectory) ? "App_Data" : dataDirectory, "rental-evidence")
            : configured, environment.ContentRootPath);
        var publicDirectory = Path.GetFullPath("wwwroot", environment.ContentRootPath);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (string.Equals(_directory, publicDirectory, comparison) ||
            _directory.StartsWith(publicDirectory + Path.DirectorySeparatorChar, comparison))
            throw Error("PublicDirectoryRejected");
    }

    public static string StorageKey(Guid id, string contentType) =>
        $"{FilePrefix}{id:N}{Extension(contentType) ?? throw Error("InvalidFormat")}";

    public static void ValidateMetadata(RentalEvidencePhoto photo)
    {
        if (photo.Id == Guid.Empty || photo.StorageKey != StorageKey(photo.Id, photo.ContentType) ||
            photo.Length is <= 0 or > MaximumBytes) throw Error("InvalidStoredPhoto");
    }

    public static async Task<MemoryStream> ReadValidatedAsync(Stream content, string contentType, long length,
        CancellationToken ct)
    {
        if (Extension(contentType) is null) throw Error("InvalidFormat");
        if (length is <= 0 or > MaximumBytes) throw Error("FileTooLarge", MaximumBytes / (1024 * 1024));
        var image = new MemoryStream((int)length);
        try
        {
            var buffer = new byte[81920];
            int read;
            while ((read = await content.ReadAsync(buffer, ct)) != 0)
            {
                if (image.Length + read > MaximumBytes) throw Error("FileTooLarge", MaximumBytes / (1024 * 1024));
                await image.WriteAsync(buffer.AsMemory(0, read), ct);
            }
            if (image.Length != length || !MatchesSignature(image.GetBuffer().AsSpan(0, (int)image.Length), contentType))
                throw Error("InvalidContent");
            image.Position = 0;
            return image;
        }
        catch { await image.DisposeAsync(); throw; }
    }

    public async Task WriteAsync(RentalEvidencePhoto photo, Stream image, CancellationToken ct)
    {
        ValidateMetadata(photo);
        var created = false;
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
            await using var destination = new FileStream(PhotoPath(photo.StorageKey), options);
            created = true;
            await image.CopyToAsync(destination, ct);
            await destination.FlushAsync(ct);
        }
        catch (Exception exception)
        {
            if (created)
            {
                try { Delete(photo.StorageKey); }
                catch (CatalogValidationException) { /* The delayed orphan sweep retries interrupted writes. */ }
            }
            if (exception is IOException or UnauthorizedAccessException) throw StorageFailed(exception);
            throw;
        }
    }

    public RentalEvidenceFile? Open(RentalEvidencePhoto photo)
    {
        ValidateMetadata(photo);
        FileStream source;
        try
        {
            source = new FileStream(PhotoPath(photo.StorageKey), FileMode.Open, FileAccess.Read,
                FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException) { return null; }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { throw StorageFailed(exception); }
        if (source.Length == photo.Length)
            return new RentalEvidenceFile(source, photo.ContentType, photo.StorageKey, photo.Length);
        source.Dispose();
        throw Error("InvalidStoredPhoto");
    }

    public void Delete(string storageKey)
    {
        try { File.Delete(PhotoPath(storageKey)); }
        catch (DirectoryNotFoundException) { }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { throw StorageFailed(exception); }
    }

    public IEnumerable<string> OldOwnedFiles(DateTime olderThanUtc)
    {
        // Never recurse, follow directories or select other applications' GUID-only documents.
        if (!Directory.Exists(_directory)) return [];
        try
        {
            return Directory.EnumerateFiles(_directory, $"{FilePrefix}*", SearchOption.TopDirectoryOnly)
                .Where(path => IsOwnedKey(Path.GetFileName(path)) && File.GetLastWriteTimeUtc(path) < olderThanUtc)
                .Select(Path.GetFileName).OfType<string>().ToArray();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { throw StorageFailed(exception); }
    }

    private string PhotoPath(string key)
    {
        if (!IsOwnedKey(key)) throw Error("InvalidStoredPhoto");
        return Path.Combine(_directory, key);
    }

    private static bool IsOwnedKey(string key)
    {
        var extension = Path.GetExtension(key);
        return extension is ".jpg" or ".png" or ".webp" && key.StartsWith(FilePrefix, StringComparison.Ordinal)
            && key.Length == FilePrefix.Length + 32 + extension.Length
            && Guid.TryParseExact(key.AsSpan(FilePrefix.Length, 32), "N", out _);
    }

    private static string? Extension(string contentType) => contentType switch
    {
        "image/jpeg" => ".jpg", "image/png" => ".png", "image/webp" => ".webp", _ => null
    };

    private static bool MatchesSignature(ReadOnlySpan<byte> content, string contentType) => contentType switch
    {
        "image/jpeg" => content.Length >= 32 && content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF
            && content[^2] == 0xFF && content[^1] == 0xD9,
        "image/png" => content.Length >= 45 && content[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
            && content[12..16].SequenceEqual("IHDR"u8) && content[^8..^4].SequenceEqual("IEND"u8),
        "image/webp" => content.Length >= 20 && content[..4].SequenceEqual("RIFF"u8)
            && content[8..12].SequenceEqual("WEBP"u8) && BinaryPrimitives.ReadUInt32LittleEndian(content[4..8]) == content.Length - 8
            && (content[12..16].SequenceEqual("VP8 "u8) || content[12..16].SequenceEqual("VP8L"u8)
                || content[12..16].SequenceEqual("VP8X"u8)),
        _ => false
    };

    private CatalogValidationException StorageFailed(Exception exception)
    {
        _logger.LogError("Falló el almacenamiento privado de evidencia de vehículos. Tipo {ErrorType}.", exception.GetType().Name);
        return new CatalogValidationException(RentalEvidenceText.Get("StorageFailed"), exception);
    }

    private static CatalogValidationException Error(string key, params object[] args) => new(RentalEvidenceText.Get(key, args));
}

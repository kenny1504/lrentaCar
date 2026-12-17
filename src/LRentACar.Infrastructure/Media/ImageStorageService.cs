using System.Net;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using LRentACar.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

public sealed class ImageStorageService : IDisposable
{
    private const string ApplicationMetadataName = "application";
    private const string ApplicationMetadataValue = "LRentACar";
    private static readonly HttpClient PublicImageClient = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    }) { Timeout = TimeSpan.FromSeconds(30) };
    private readonly Lazy<S3StorageConfiguration> _options;
    private readonly Lazy<IAmazonS3> _client;
    private readonly ILogger<ImageStorageService> _logger;
    public long MaximumFileSizeBytes { get; }
    public int MaximumImagesPerVehicle { get; }

    public ImageStorageService(IConfiguration configuration, ILogger<ImageStorageService> logger)
    {
        _logger = logger;
        MaximumFileSizeBytes = configuration.GetValue<long?>("Data:MaxImageBytes") ?? 10 * 1024 * 1024;
        MaximumImagesPerVehicle = configuration.GetValue<int?>("Data:MaxImagesPerVehicle") ?? 12;
        if (MaximumFileSizeBytes is < 1024 or > 10 * 1024 * 1024)
            throw new InvalidOperationException("Data:MaxImageBytes debe estar entre 1 KB y 10 MB.");
        if (MaximumImagesPerVehicle is < 1 or > 50)
            throw new InvalidOperationException("Data:MaxImagesPerVehicle debe estar entre 1 y 50.");
        // Public catalog requests never resolve AWS credentials or require an S3 configuration.
        _options = new Lazy<S3StorageConfiguration>(() => S3StorageConfiguration.Read(configuration));
        _client = new Lazy<IAmazonS3>(() => CreateClient(_options.Value));
    }

    public async Task<string> SaveAsync(Stream content, string originalFileName, string? contentType = null, CancellationToken ct = default)
    {
        var options = _options.Value;
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (extension == ".jpeg") extension = ".jpg";
        if (extension is not (".jpg" or ".png" or ".webp"))
            throw new CatalogValidationException("Utiliza fotografías JPG, PNG o WebP.");
        var expectedMime = extension switch { ".jpg" => "image/jpeg", ".png" => "image/png", _ => "image/webp" };
        if (!string.IsNullOrEmpty(contentType) && !string.Equals(contentType, expectedMime, StringComparison.OrdinalIgnoreCase))
            throw new CatalogValidationException("El tipo de archivo no coincide con la fotografía.");

        // Bound and validate the entire stream before making any upload. No local image or temporary files.
        await using var image = new MemoryStream();
        var buffer = new byte[81920];
        int read;
        while ((read = await content.ReadAsync(buffer, ct)) != 0)
        {
            if (image.Length + read > MaximumFileSizeBytes)
                throw new CatalogValidationException($"Cada fotografía debe pesar como máximo {MaximumFileSizeBytes / (1024 * 1024)} MB.");
            await image.WriteAsync(buffer.AsMemory(0, read), ct);
        }
        if (!MatchesSignature(image.GetBuffer().AsSpan(0, (int)Math.Min(image.Length, 12)), extension))
            throw new CatalogValidationException("El archivo no contiene una imagen JPG, PNG o WebP válida.");
        image.Position = 0;
        var key = options.CreateObjectKey($"{Guid.NewGuid():N}{extension}");
        var request = new PutObjectRequest
        {
            BucketName = options.BucketName, Key = key, InputStream = image,
            ContentType = expectedMime, AutoCloseStream = false
        };
        request.Metadata[ApplicationMetadataName] = ApplicationMetadataValue;
        request.Headers.CacheControl = "public, max-age=86400";
        if (options.UsePublicReadAcl) request.CannedACL = S3CannedACL.PublicRead;
        try
        {
            await _client.Value.PutObjectAsync(request, ct);
            return options.CreatePublicUrl(key);
        }
        catch (Exception exception) when (IsOperationalFailure(exception, ct))
        {
            throw OperationFailed("cargar", exception);
        }
    }

    public bool IsStoredImagePath(string path)
    {
        try { return _options.Value.TryGetObjectKey(path, out _); }
        catch (CatalogValidationException) { return false; }
    }

    public async Task<bool> ExistsAsync(string publicPath, CancellationToken ct = default)
    {
        var options = _options.Value;
        if (!options.TryGetObjectKey(publicPath, out var key)) return false;
        var metadata = await GetMetadataAsync(options, key, ct);
        return metadata is not null && IsOwnedObject(key, metadata);
    }

    private async Task<ImageMetadata?> GetMetadataAsync(S3StorageConfiguration options, string key, CancellationToken ct)
    {
        try
        {
            // The existing bucket grants anonymous PublicRead while its IAM identity can deny signed reads.
            // Read only the validated bucket's native HTTPS endpoint; never follow redirects or send credentials.
            var url = $"{options.NativeBucketBaseUri.AbsoluteUri.TrimEnd('/')}/{key}";
            using var request = new HttpRequestMessage(HttpMethod.Head, url);
            using var response = await PublicImageClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if (response.StatusCode == HttpStatusCode.NotFound) return null;
            response.EnsureSuccessStatusCode();
            var application = response.Headers.TryGetValues("x-amz-meta-" + ApplicationMetadataName, out var values)
                ? values.FirstOrDefault() : null;
            return new ImageMetadata(application);
        }
        catch (Exception exception) when (IsOperationalFailure(exception, ct))
        {
            throw OperationFailed("comprobar", exception);
        }
    }

    public async Task DeleteAsync(string publicPath, CancellationToken ct = default)
    {
        var options = _options.Value;
        if (!options.TryGetObjectKey(publicPath, out var key))
            throw new CatalogValidationException("La fotografía no pertenece al almacenamiento Amazon S3 configurado para este sitio.");
        var metadata = await GetMetadataAsync(options, key, ct);
        if (metadata is null) return;
        if (!IsOwnedObject(key, metadata))
            throw new CatalogValidationException("La fotografía pertenece a otra aplicación y no se puede eliminar desde este sitio.");
        try
        {
            await _client.Value.DeleteObjectAsync(new DeleteObjectRequest { BucketName = options.BucketName, Key = key }, ct);
        }
        catch (Exception exception) when (IsOperationalFailure(exception, ct))
        {
            throw OperationFailed("eliminar", exception);
        }
    }

    // Physical cleanup must not undo a committed database deletion or hide an upload failure.
    public async Task<bool> TryDeleteAsync(string publicPath, CancellationToken ct = default)
    {
        try { await DeleteAsync(publicPath, ct); return true; }
        catch (Exception exception) when (exception is CatalogValidationException or OperationCanceledException)
        {
            _logger.LogWarning("No se completó la eliminación física de una imagen S3. Tipo de error: {ErrorType}.", exception.GetType().Name);
            return false;
        }
    }

    public void Dispose()
    {
        if (_client.IsValueCreated) _client.Value.Dispose();
    }

    private sealed record ImageMetadata(string? Application);

    private static bool IsOwnedObject(string key, ImageMetadata metadata) =>
        key.StartsWith("lrentacar/", StringComparison.Ordinal) ||
        string.Equals(metadata.Application, ApplicationMetadataValue, StringComparison.Ordinal);

    private static IAmazonS3 CreateClient(S3StorageConfiguration options)
    {
        var configuration = new AmazonS3Config
        {
            RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region),
            ForcePathStyle = options.BucketName.Contains('.'), Timeout = TimeSpan.FromSeconds(30), MaxErrorRetry = 2
        };
        // The default SDK chain supports environment variables, profiles, container credentials and IAM roles.
        return options.AccessKey is not null && options.SecretKey is not null
            ? new AmazonS3Client(new BasicAWSCredentials(options.AccessKey, options.SecretKey), configuration)
            : new AmazonS3Client(configuration);
    }

    private CatalogValidationException OperationFailed(string operation, Exception exception)
    {
        // No exception messages, secrets, HTTP headers or signed request details in logs.
        if (exception is AmazonS3Exception s3)
            _logger.LogError("Falló una operación S3: {Operation}. Estado {Status}; código {ErrorCode}; solicitud {RequestId}.", operation, (int)s3.StatusCode, s3.ErrorCode, s3.RequestId);
        else
            _logger.LogError("Falló una operación S3: {Operation}. Tipo de error {ErrorType}.", operation, exception.GetType().Name);
        return new CatalogValidationException($"No se pudo {operation} la fotografía en Amazon S3. Revisa la configuración, las credenciales y los permisos del almacenamiento e intenta nuevamente.", exception);
    }

    private static bool IsOperationalFailure(Exception exception, CancellationToken ct) =>
        exception is AmazonClientException or AmazonS3Exception or HttpRequestException or IOException ||
        exception is OperationCanceledException && !ct.IsCancellationRequested;

    private static bool MatchesSignature(ReadOnlySpan<byte> header, string extension) => extension switch
    {
        ".jpg" => header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
        ".png" => header.Length >= 8 && header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
        ".webp" => header.Length >= 12 && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8),
        _ => false
    };
}

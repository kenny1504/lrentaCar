using System.Net;
using System.Text.RegularExpressions;
using LRentACar.Core;
using Microsoft.Extensions.Configuration;

namespace LRentACar.Infrastructure;

internal sealed partial class S3StorageConfiguration
{
    public required string BucketName { get; init; }
    public required string Region { get; init; }
    public required string KeyPrefix { get; init; }
    public required Uri PublicBaseUri { get; init; }
    public required Uri NativeBucketBaseUri { get; init; }
    public bool UsePublicReadAcl { get; init; }
    public string? AccessKey { get; init; }
    public string? SecretKey { get; init; }

    public static S3StorageConfiguration Read(IConfiguration configuration)
    {
        var bucket = configuration["AmazonS3:UrlBucket"]?.Trim();
        if (string.IsNullOrWhiteSpace(bucket))
            throw new CatalogValidationException("El almacenamiento de fotografías no está configurado. Configura AmazonS3:UrlBucket y las credenciales AWS del servidor.");
        if (!BucketPattern().IsMatch(bucket) || bucket.Contains("..") || bucket.Contains(".-") || bucket.Contains("-.") || IPAddress.TryParse(bucket, out _))
            throw new CatalogValidationException("AmazonS3:UrlBucket debe contener únicamente un nombre válido de bucket S3, sin dirección URL.");

        var region = configuration["AmazonS3:Region"]?.Trim();
        if (string.IsNullOrEmpty(region)) region = "eu-north-1";
        if (!RegionPattern().IsMatch(region))
            throw new CatalogValidationException("AmazonS3:Region debe contener un identificador de región AWS válido.");
        var keyPrefix = configuration["AmazonS3:KeyPrefix"]?.Trim().Trim('/') ?? string.Empty;
        if (keyPrefix.Length > 128 || keyPrefix.Length > 0 && !PrefixPattern().IsMatch(keyPrefix))
            throw new CatalogValidationException("AmazonS3:KeyPrefix debe utilizar carpetas con letras, números, guiones o guiones bajos, sin puntos ni rutas relativas.");

        var suffix = region.StartsWith("cn-", StringComparison.Ordinal) ? "amazonaws.com.cn" : "amazonaws.com";
        var nativeBaseUrl = bucket.Contains('.') ? $"https://s3.{region}.{suffix}/{bucket}" : $"https://{bucket}.s3.{region}.{suffix}";
        var baseUrl = configuration["AmazonS3:PublicBaseUrl"]?.Trim().TrimEnd('/');
        // Match the public URL used by Smart TPV Nova while retaining the regional endpoint as an accepted alias.
        if (string.IsNullOrEmpty(baseUrl)) baseUrl = bucket.Contains('.') ? nativeBaseUrl : $"https://{bucket}.s3.{suffix}";
        if (!IsSafeHttpsUrl(baseUrl, out var publicBaseUri) || !BasePathPattern().IsMatch(publicBaseUri.AbsolutePath) || baseUrl.Length + keyPrefix.Length + 40 > 2048)
            throw new CatalogValidationException("AmazonS3:PublicBaseUrl debe ser una URL HTTPS de S3 o CDN, sin credenciales, puertos especiales, consultas, fragmentos ni rutas relativas.");

        var accessKey = configuration["AmazonS3:AwsAccesKey"];
        var secretKey = configuration["AmazonS3:AwsSecretKey"];
        accessKey = string.IsNullOrWhiteSpace(accessKey) ? null : accessKey.Trim();
        secretKey = string.IsNullOrWhiteSpace(secretKey) ? null : secretKey;
        if ((accessKey is null) != (secretKey is null))
            throw new CatalogValidationException("Si utilizas la configuración compatible AwsAccesKey/AwsSecretKey, proporciona ambas claves mediante secretos; alternativamente usa la cadena de credenciales AWS.");
        var aclText = configuration["AmazonS3:UsePublicReadAcl"];
        if (!string.IsNullOrWhiteSpace(aclText) && !bool.TryParse(aclText, out _))
            throw new CatalogValidationException("AmazonS3:UsePublicReadAcl debe ser true o false.");

        return new S3StorageConfiguration
        {
            BucketName = bucket, Region = region, KeyPrefix = keyPrefix,
            PublicBaseUri = publicBaseUri, NativeBucketBaseUri = new Uri(nativeBaseUrl),
            UsePublicReadAcl = bool.TryParse(aclText, out var useAcl) && useAcl,
            AccessKey = accessKey, SecretKey = secretKey
        };
    }

    public string CreatePublicUrl(string key) => $"{PublicBaseUri.AbsoluteUri.TrimEnd('/')}/{key}";

    public string CreateObjectKey(string fileName) => string.IsNullOrEmpty(KeyPrefix) ? fileName : $"{KeyPrefix}/{fileName}";

    public bool TryGetObjectKey(string value, out string key)
    {
        key = string.Empty;
        if (string.IsNullOrEmpty(value) || value.Length > 2048 || !IsSafeHttpsUrl(value, out var uri)) return false;
        foreach (var allowedBase in new[] { PublicBaseUri, NativeBucketBaseUri })
        {
            if (!string.Equals(uri.IdnHost, allowedBase.IdnHost, StringComparison.OrdinalIgnoreCase)) continue;
            // Keep existing lrentacar/ images usable after switching new uploads to the shared bucket root.
            var prefixes = string.IsNullOrEmpty(KeyPrefix) ? new[] { string.Empty, "lrentacar" } : new[] { KeyPrefix };
            foreach (var prefix in prefixes)
            {
                var expectedPrefix = allowedBase.AbsolutePath.TrimEnd('/') + "/" + (prefix.Length == 0 ? string.Empty : prefix + "/");
                if (!uri.AbsolutePath.StartsWith(expectedPrefix, StringComparison.Ordinal)) continue;
                var fileName = uri.AbsolutePath[expectedPrefix.Length..];
                if (!ImageFilePattern().IsMatch(fileName)) continue;
                key = prefix.Length == 0 ? fileName : prefix + "/" + fileName;
                return true;
            }
        }
        return false;
    }

    private static bool IsSafeHttpsUrl(string value, out Uri uri)
    {
        uri = null!;
        if (string.IsNullOrEmpty(value) || value.Any(character => char.IsWhiteSpace(character) || char.IsControl(character)) || value.Contains('%') || value.Contains('\\') || value.Contains("/../") || value.Contains("/./") || value.EndsWith("/..") || value.EndsWith("/.")) return false;
        return Uri.TryCreate(value, UriKind.Absolute, out uri!) && uri.Scheme == Uri.UriSchemeHttps &&
            uri.IsDefaultPort && string.IsNullOrEmpty(uri.UserInfo) && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment) &&
            !string.IsNullOrEmpty(uri.Host) && !uri.IsLoopback && !IPAddress.TryParse(uri.Host, out _);
    }

    [GeneratedRegex(@"^[a-z0-9][a-z0-9.-]{1,61}[a-z0-9]$", RegexOptions.CultureInvariant)]
    private static partial Regex BucketPattern();
    [GeneratedRegex(@"^[a-z]{2}(?:-[a-z]+){1,3}-[0-9]+$", RegexOptions.CultureInvariant)]
    private static partial Regex RegionPattern();
    [GeneratedRegex(@"^[A-Za-z0-9_-]+(?:/[A-Za-z0-9_-]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex PrefixPattern();
    [GeneratedRegex(@"^/[A-Za-z0-9._/-]*$", RegexOptions.CultureInvariant)]
    private static partial Regex BasePathPattern();
    [GeneratedRegex(@"^[a-f0-9]{32}\.(jpg|png|webp)$", RegexOptions.CultureInvariant)]
    private static partial Regex ImageFilePattern();
}

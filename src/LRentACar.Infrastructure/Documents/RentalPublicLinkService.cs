using System.Security.Cryptography;
using LRentACar.Core;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;

namespace LRentACar.Infrastructure;

public sealed class RentalPublicLinkService : IRentalPublicLinkService
{
    private readonly IDataProtector protector;
    private readonly Uri publicBaseUri;

    public RentalPublicLinkService(IDataProtectionProvider protectionProvider, IConfiguration configuration)
    {
        // Purpose isolation prevents authentication cookies or another protected value being used as a rental link.
        protector = protectionProvider.CreateProtector("LRentACar.RentalPublicAccess.v1");
        var configuredBaseUrl = configuration["Seo:PublicBaseUrl"]?.Trim();
        if (!Uri.TryCreate(configuredBaseUrl, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.IsLoopback || uri.UserInfo.Length != 0
            || uri.AbsolutePath != "/" || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            throw new InvalidOperationException("Seo:PublicBaseUrl debe ser el origen HTTPS público, sin ruta, credenciales, parámetros ni fragmento.");
        publicBaseUri = uri;
    }

    public string CreateUrl(Guid rentalId) => new Uri(publicBaseUri, CreatePath(rentalId)).AbsoluteUri;

    public string CreatePath(Guid rentalId)
    {
        if (rentalId == Guid.Empty) throw new ArgumentException("A rental identifier is required.", nameof(rentalId));
        // Data Protection supplies authenticated encryption and a fresh random value for every link.
        // No expiry is attached: a printed QR must remain usable while its persisted protection keys exist.
        return "/contratacion/" + protector.Protect(rentalId.ToString("N"));
    }

    public bool TryResolveId(string? token, out Guid rentalId)
    {
        rentalId = Guid.Empty;
        // Bound anonymous input before allocating/decrypting. Only the canonical URL-safe alphabet is accepted.
        if (token is null || token.Length is < 100 or > 512
            || token.Any(character => !char.IsAsciiLetterOrDigit(character) && character is not '-' and not '_'))
            return false;
        try
        {
            return Guid.TryParseExact(protector.Unprotect(token), "N", out rentalId) && rentalId != Guid.Empty;
        }
        catch (Exception exception) when (exception is CryptographicException or FormatException)
        {
            // Invalid, modified and unknown-key tokens all have the same public outcome. Never log bearer links.
            rentalId = Guid.Empty;
            return false;
        }
    }
}

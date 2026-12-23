using System.Globalization;
using LRentACar.Core;

namespace LRentACar.Infrastructure;

public sealed class RentalPublicAccessService(
    IRentalPublicLinkService links,
    IRentalDocumentService documents,
    IRentalEvidenceService evidence) : IRentalPublicAccessService
{
    public async Task<PublicRentalData?> GetAsync(string? token, CultureInfo culture, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(culture);
        // No rental lookup is performed until the authenticated token has been validated.
        if (!links.TryResolveId(token, out var rentalId)) return null;
        var document = await documents.GetDocumentAsync(rentalId, ct);
        if (document is null) return null;
        var photos = await evidence.ListAsync(rentalId, ct);
        var now = DateTime.UtcNow;
        var images = photos.Where(photo => photo.RentalId == rentalId && photo.ExpiresAtUtc > now)
            .OrderBy(photo => photo.UploadedAtUtc).ThenBy(photo => photo.Id)
            .Select(photo => new PublicRentalImage(photo.Id, photo.UploadedAtUtc, photo.ExpiresAtUtc))
            .ToArray();
        var presentation = RentalDocumentPresentation.Create(document, culture, showMissingValueText: false) with { DigitalAccess = null };
        return new PublicRentalData(presentation, document.Rental.Status, images);
    }

    public async Task<PublicRentalImageFile?> GetImageAsync(string? token, Guid photoId, CancellationToken ct = default)
    {
        if (photoId == Guid.Empty || !links.TryResolveId(token, out var rentalId)) return null;
        // OpenReadAsync checks the rental/photo relationship and the original retention deadline in SQL
        // before opening private storage. An unrelated, removed or expired photo has the same null result.
        var file = await evidence.OpenReadAsync(rentalId, photoId, ct);
        if (file is null) return null;
        // Transfer stream ownership to the public result; do not carry the private file name across this boundary.
        return new PublicRentalImageFile(file.Content, file.ContentType, file.Length);
    }
}

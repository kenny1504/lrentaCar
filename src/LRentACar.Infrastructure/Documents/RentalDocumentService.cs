using System.Globalization;
using LRentACar.Core;
using Microsoft.AspNetCore.Hosting;
using QRCoder;

namespace LRentACar.Infrastructure;

public sealed class RentalDocumentService(
    IAdminRentalService rentals, ICatalogService catalog, IAdminCatalogService adminCatalog,
    IWebHostEnvironment environment, IRentalPublicLinkService publicLinks) : IRentalDocumentService
{
    public async Task<RentalDocumentData?> GetDocumentAsync(Guid rentalId, CancellationToken ct = default)
    {
        var rental = await rentals.GetRentalAsync(rentalId, ct);
        if (rental is null) return null;
        var business = await catalog.GetBusinessContentAsync(ct);
        var vehicle = await adminCatalog.GetVehicleAsync(rental.Quote.VehicleId, ct);
        var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "es";
        var digitalUrl = publicLinks.CreateUrl(rentalId) + "?lang=" + language;
        using var qrData = QRCodeGenerator.GenerateQrCode(digitalUrl, QRCodeGenerator.ECCLevel.M);
        using var qrCode = new PngByteQRCode(qrData);
        // PDFsharp Core accepts indexed PNG with an RGB palette, unlike 1-bit grayscale PNG.
        var digitalAccess = new RentalDocumentDigitalAccess(digitalUrl, qrCode.GetGraphic(8, [0, 0, 0], [255, 255, 255]));
        return new RentalDocumentData(rental, business, vehicle?.Year, vehicle?.Drivetrain, digitalAccess);
    }

    public byte[] GeneratePdf(RentalDocumentData data, CultureInfo culture)
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        return RentalPdfRenderer.Render(RentalDocumentPresentation.Create(data, culture, showMissingValueText: false), culture, webRoot);
    }
}

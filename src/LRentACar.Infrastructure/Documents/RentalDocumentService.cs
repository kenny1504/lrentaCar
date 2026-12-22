using System.Globalization;
using LRentACar.Core;
using Microsoft.AspNetCore.Hosting;

namespace LRentACar.Infrastructure;

public sealed class RentalDocumentService(
    IAdminRentalService rentals, ICatalogService catalog, IWebHostEnvironment environment) : IRentalDocumentService
{
    public async Task<RentalDocumentData?> GetDocumentAsync(Guid rentalId, CancellationToken ct = default)
    {
        var rental = await rentals.GetRentalAsync(rentalId, ct);
        if (rental is null) return null;
        var business = await catalog.GetBusinessContentAsync(ct);
        return new RentalDocumentData(rental, business);
    }

    public byte[] GeneratePdf(RentalDocumentData data, CultureInfo culture)
    {
        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        return RentalPdfRenderer.Render(RentalDocumentPresentation.Create(data, culture, showMissingValueText: false), culture, webRoot);
    }
}

namespace LRentACar.Core;

public sealed class CatalogFilter
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string Currency { get; set; } = "USD";
    public string Period { get; set; } = "day";
    public decimal? MinimumPrice { get; set; }
    public decimal? MaximumPrice { get; set; }
    public string Sort { get; set; } = "recommended";
}

public sealed record BusinessContent(
    BusinessSettings Settings,
    IReadOnlyList<Location> Locations,
    IReadOnlyList<SocialLink> SocialLinks);

public interface ICatalogService
{
    Task<IReadOnlyList<Vehicle>> GetVehiclesAsync(CatalogFilter? filter = null, CancellationToken ct = default);
    Task<Vehicle?> GetVehicleBySlugAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default);
    Task<BusinessContent> GetBusinessContentAsync(CancellationToken ct = default);
}

public interface IAdminCatalogService
{
    Task<IReadOnlyList<Vehicle>> GetVehiclesAsync(CancellationToken ct = default);
    Task<Vehicle?> GetVehicleAsync(Guid id, CancellationToken ct = default);
    Task<Guid> SaveVehicleAsync(Vehicle vehicle, CancellationToken ct = default);
    Task DeleteVehicleAsync(Guid id, CancellationToken ct = default);
    Task<Guid> SaveCategoryAsync(Category category, CancellationToken ct = default);
    Task DeleteCategoryAsync(Guid id, CancellationToken ct = default);
    Task SaveBusinessSettingsAsync(BusinessSettings settings, CancellationToken ct = default);
    Task<Guid> SaveLocationAsync(Location location, CancellationToken ct = default);
    Task DeleteLocationAsync(Guid id, CancellationToken ct = default);
    Task<Guid> SaveSocialLinkAsync(SocialLink link, CancellationToken ct = default);
    Task DeleteSocialLinkAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddPhotoAsync(Guid vehicleId, string path, string altText, CancellationToken ct = default);
    Task DeletePhotoAsync(Guid photoId, CancellationToken ct = default);
    Task UpdatePhotoAltTextAsync(Guid photoId, string altText, CancellationToken ct = default);
    Task ReorderPhotosAsync(Guid vehicleId, IReadOnlyList<Guid> photoIds, CancellationToken ct = default);
}

public static class VehiclePricing
{
    public static decimal? GetPrice(Vehicle vehicle, string currency = "USD", string period = "day") =>
        (currency.ToUpperInvariant(), period.ToLowerInvariant()) switch
        {
            ("NIO", "hour") => vehicle.HourlyNio,
            ("NIO", _) => vehicle.DailyNio,
            (_, "hour") => vehicle.HourlyUsd,
            _ => vehicle.DailyUsd
        };

    public static decimal? GetMinimumTotal(Vehicle vehicle, BusinessSettings settings, string currency = "USD", string period = "day")
    {
        var days = settings.MinimumRentalDays;
        var units = period.Equals("hour", StringComparison.OrdinalIgnoreCase) ? days * 24 : days;
        return GetPrice(vehicle, currency, period) is { } price ? decimal.Round(price * units, 2, MidpointRounding.AwayFromZero) : null;
    }
}

public sealed class CatalogValidationException(string message, Exception? innerException = null) : Exception(message, innerException);

using System.Text.Json;
using LRentACar.Core;

namespace VisualPreview;

// Disconnected public seed snapshot. All edits are process-local and discarded on exit.
internal sealed class PreviewCatalog : ICatalogService, IAdminCatalogService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly object _sync = new();
    private readonly List<Vehicle> _vehicles = [];
    private readonly List<Category> _categories = [];
    private readonly List<Location> _locations = [];
    private readonly List<SocialLink> _social = [];
    private BusinessSettings _business = new() { Name = "L Rent A Car", LogoPath = "/images/logo.png", WhatsAppNumber = "50500000000" };

    public PreviewCatalog(string workspace)
    {
        if (Environment.GetEnvironmentVariable("VISUAL_PREVIEW_WHATSAPP") == "missing")
            _business.WhatsAppNumber = string.Empty;
        var categoryNames = new[] { ("SUV", "suv"), ("4x4", "4x4"), ("Sedán", "sedan"), ("Compacto", "compacto"), ("Microbús", "microbus"), ("Pickup", "pickup") };
        _categories.AddRange(categoryNames.Select((item, index) => new Category
        { Id = Guid.Parse($"7209f6d1-0000-4000-8000-{index + 1:D12}"), Name = item.Item1, Slug = item.Item2, SortOrder = index }));
        // Historical public image paths, never a fresh DB connection or a storage operation.
        var imageMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var verifiedImages = Path.Combine(workspace, ".tools", "runtime", "catalogue-verification.json");
        if (File.Exists(verifiedImages))
        {
            using var verified = JsonDocument.Parse(File.ReadAllText(verifiedImages));
            if (verified.RootElement.TryGetProperty("Details", out var details))
                foreach (var entry in details.EnumerateArray())
                    if (entry.TryGetProperty("Name", out var name) && entry.TryGetProperty("PhotoUrl", out var photo)
                        && name.GetString() is { } key && photo.GetString() is { } path
                        && Uri.TryCreate(path, UriKind.Absolute, out var url) && url.Scheme == Uri.UriSchemeHttps)
                        imageMap[key] = path;
        }
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(workspace, "src", "LRentACar.Web", "Seed", "catalogue.json")));
        foreach (var source in manifest.RootElement.GetProperty("vehicles").EnumerateArray())
        {
            var vehicle = source.Deserialize<Vehicle>(JsonOptions)!;
            vehicle.IsPublished = true;
            vehicle.SortOrder = _vehicles.Count;
            vehicle.CategoryId = _categories.Single(category => category.Slug == source.GetProperty("categorySlug").GetString()).Id;
            vehicle.Photos = source.GetProperty("photos").EnumerateArray().Select((photo, index) => new VehiclePhoto
            {
                Id = photo.GetProperty("id").GetGuid(), VehicleId = vehicle.Id, SortOrder = index,
                Path = imageMap.GetValueOrDefault(vehicle.Name, photo.GetProperty("sourceUrl").GetString()!),
                AltText = photo.GetProperty("altText").GetString() ?? vehicle.Name
            }).ToList();
            _vehicles.Add(vehicle);
        }
    }

    public Task<IReadOnlyList<Vehicle>> GetVehiclesAsync(CatalogFilter? filter = null, CancellationToken ct = default)
    {
        lock (_sync)
        {
            filter ??= new();
            var currency = filter.Currency == "NIO" && _business.NioEnabled ? "NIO" : _business.UsdEnabled ? "USD" : "NIO";
            var period = filter.Period == "hour" && _business.HourlyRentalEnabled ? "hour" : _business.DailyRentalEnabled ? "day" : "hour";
            IEnumerable<Vehicle> result = _vehicles.Where(vehicle => vehicle.IsPublished);
            if (!string.IsNullOrWhiteSpace(filter.Category)) result = result.Where(vehicle => _categories.Any(category => category.Id == vehicle.CategoryId && category.Slug == filter.Category));
            if (!string.IsNullOrWhiteSpace(filter.Search)) result = result.Where(vehicle => $"{vehicle.Name} {vehicle.Brand} {vehicle.Model} {vehicle.Year}".Contains(filter.Search.Trim(), StringComparison.OrdinalIgnoreCase));
            if (filter.MinimumPrice.HasValue) result = result.Where(vehicle => VehiclePricing.GetPrice(vehicle, currency, period) >= filter.MinimumPrice);
            if (filter.MaximumPrice.HasValue) result = result.Where(vehicle => VehiclePricing.GetPrice(vehicle, currency, period) <= filter.MaximumPrice);
            result = filter.Sort switch
            {
                "price-asc" => result.OrderBy(vehicle => VehiclePricing.GetPrice(vehicle, currency, period) is null).ThenBy(vehicle => VehiclePricing.GetPrice(vehicle, currency, period)).ThenBy(vehicle => vehicle.Name),
                "price-desc" => result.OrderBy(vehicle => VehiclePricing.GetPrice(vehicle, currency, period) is null).ThenByDescending(vehicle => VehiclePricing.GetPrice(vehicle, currency, period)).ThenBy(vehicle => vehicle.Name),
                "name" => result.OrderBy(vehicle => vehicle.Name),
                _ => result.OrderBy(vehicle => vehicle.SortOrder).ThenBy(vehicle => vehicle.Name)
            };
            return Task.FromResult<IReadOnlyList<Vehicle>>(Clone(result.ToList()));
        }
    }
    Task<IReadOnlyList<Vehicle>> IAdminCatalogService.GetVehiclesAsync(CancellationToken ct)
    { lock (_sync) return Task.FromResult<IReadOnlyList<Vehicle>>(Clone(_vehicles.OrderBy(v => v.SortOrder).ThenBy(v => v.Name).ToList())); }
    public Task<Vehicle?> GetVehicleBySlugAsync(string slug, CancellationToken ct = default)
    { lock (_sync) return Task.FromResult(CloneOrNull(_vehicles.SingleOrDefault(v => v.Slug == slug && v.IsPublished))); }
    public Task<Vehicle?> GetVehicleAsync(Guid id, CancellationToken ct = default)
    { lock (_sync) return Task.FromResult(CloneOrNull(_vehicles.SingleOrDefault(v => v.Id == id))); }
    public Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default)
    { lock (_sync) return Task.FromResult<IReadOnlyList<Category>>(Clone(_categories.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToList())); }
    public Task<BusinessContent> GetBusinessContentAsync(CancellationToken ct = default)
    { lock (_sync) return Task.FromResult(new BusinessContent(Clone(_business), Clone(_locations), Clone(_social))); }

    public Task<Guid> SaveVehicleAsync(Vehicle vehicle, CancellationToken ct = default)
    {
        lock (_sync)
        {
            if (vehicle.IsPublished && vehicle.Photos.Count == 0) throw new CatalogValidationException("Guarda el vehículo como borrador y agrega una fotografía antes de publicarlo.");
            Replace(_vehicles, vehicle, item => item.Id);
            return Task.FromResult(vehicle.Id);
        }
    }
    public Task DeleteVehicleAsync(Guid id, CancellationToken ct = default)
    { lock (_sync) _vehicles.RemoveAll(v => v.Id == id); return Task.CompletedTask; }
    public Task<Guid> SaveCategoryAsync(Category category, CancellationToken ct = default)
    { lock (_sync) Replace(_categories, category, item => item.Id); return Task.FromResult(category.Id); }
    public Task DeleteCategoryAsync(Guid id, CancellationToken ct = default)
    {
        lock (_sync)
        {
            if (_vehicles.Any(v => v.CategoryId == id)) throw new CatalogValidationException("La categoría está en uso por vehículos del catálogo.");
            _categories.RemoveAll(category => category.Id == id);
        }
        return Task.CompletedTask;
    }
    public Task SaveBusinessSettingsAsync(BusinessSettings settings, CancellationToken ct = default)
    { lock (_sync) _business = Clone(settings); return Task.CompletedTask; }
    public Task<Guid> SaveLocationAsync(Location location, CancellationToken ct = default)
    { lock (_sync) Replace(_locations, location, item => item.Id); return Task.FromResult(location.Id); }
    public Task DeleteLocationAsync(Guid id, CancellationToken ct = default)
    { lock (_sync) _locations.RemoveAll(location => location.Id == id); return Task.CompletedTask; }
    public Task<Guid> SaveSocialLinkAsync(SocialLink link, CancellationToken ct = default)
    { lock (_sync) Replace(_social, link, item => item.Id); return Task.FromResult(link.Id); }
    public Task DeleteSocialLinkAsync(Guid id, CancellationToken ct = default)
    { lock (_sync) _social.RemoveAll(link => link.Id == id); return Task.CompletedTask; }
    public Task<Guid> AddPhotoAsync(Guid vehicleId, string path, string altText, CancellationToken ct = default) =>
        Task.FromException<Guid>(new CatalogValidationException("Vista previa: no se agregan archivos ni se contacta Amazon S3."));
    public Task DeletePhotoAsync(Guid photoId, CancellationToken ct = default)
    { lock (_sync) foreach (var vehicle in _vehicles) vehicle.Photos.RemoveAll(photo => photo.Id == photoId); return Task.CompletedTask; }
    public Task UpdatePhotoAltTextAsync(Guid photoId, string altText, CancellationToken ct = default)
    { lock (_sync) foreach (var photo in _vehicles.SelectMany(v => v.Photos).Where(p => p.Id == photoId)) photo.AltText = altText; return Task.CompletedTask; }
    public Task ReorderPhotosAsync(Guid vehicleId, IReadOnlyList<Guid> photoIds, CancellationToken ct = default)
    {
        lock (_sync)
        {
            var vehicle = _vehicles.SingleOrDefault(v => v.Id == vehicleId);
            if (vehicle is not null) for (var index = 0; index < photoIds.Count; index++)
            { var photo = vehicle.Photos.SingleOrDefault(p => p.Id == photoIds[index]); if (photo is not null) photo.SortOrder = index; }
        }
        return Task.CompletedTask;
    }

    private static T Clone<T>(T item) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(item))!;
    private static Vehicle? CloneOrNull(Vehicle? item) => item is null ? null : Clone(item);
    private static void Replace<T>(List<T> items, T item, Func<T, Guid> key)
    { items.RemoveAll(existing => key(existing) == key(item)); items.Add(Clone(item)); }
}

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class RentalCatalogService(
    IDbContextFactory<RentalsDbContext> contextFactory,
    ImageStorageService images) : ICatalogService, IAdminCatalogService
{
    public async Task<IReadOnlyList<Vehicle>> GetVehiclesAsync(CatalogFilter? filter = null, CancellationToken ct = default)
    {
        filter ??= new CatalogFilter();
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var settings = await db.BusinessSettings.AsNoTracking().SingleAsync(ct);
        var currency = NormalizeCurrency(filter.Currency, settings);
        var period = NormalizePeriod(filter.Period, settings);
        var query = db.Vehicles.AsNoTracking().Where(v => v.IsPublished);
        if (!string.IsNullOrWhiteSpace(filter.Category))
            query = query.Where(v => db.Categories.Any(c => c.Id == v.CategoryId && c.Slug == filter.Category));

        // Apply the same explicit currency/period selection to filtering and ordering in C#.
        IEnumerable<Vehicle> vehicles = await query.Include(v => v.Photos.OrderBy(p => p.SortOrder)).ToListAsync(ct);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            vehicles = vehicles.Where(v => $"{v.Name} {v.Brand} {v.Model} {v.Year}".Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.MinimumPrice.HasValue)
            vehicles = vehicles.Where(v => VehiclePricing.GetPrice(v, currency, period) >= filter.MinimumPrice.Value);
        if (filter.MaximumPrice.HasValue)
            vehicles = vehicles.Where(v => VehiclePricing.GetPrice(v, currency, period) <= filter.MaximumPrice.Value);

        vehicles = filter.Sort switch
        {
            "price-asc" => vehicles.OrderBy(v => VehiclePricing.GetPrice(v, currency, period) is null)
                .ThenBy(v => VehiclePricing.GetPrice(v, currency, period)).ThenBy(v => v.Name),
            "price-desc" => vehicles.OrderBy(v => VehiclePricing.GetPrice(v, currency, period) is null)
                .ThenByDescending(v => VehiclePricing.GetPrice(v, currency, period)).ThenBy(v => v.Name),
            "name" => vehicles.OrderBy(v => v.Name),
            _ => vehicles.OrderBy(v => v.SortOrder).ThenBy(v => v.Name)
        };
        return vehicles.ToList();
    }

    public async Task<Vehicle?> GetVehicleBySlugAsync(string slug, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.Vehicles.AsNoTracking().Include(v => v.Photos.OrderBy(p => p.SortOrder))
            .SingleOrDefaultAsync(v => v.Slug == slug && v.IsPublished, ct);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.Categories.AsNoTracking().OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToListAsync(ct);
    }

    public async Task<BusinessContent> GetBusinessContentAsync(CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var settings = await db.BusinessSettings.AsNoTracking().SingleAsync(ct);
        var locations = await db.Locations.AsNoTracking().OrderByDescending(l => l.IsPrimary).ThenBy(l => l.Name).ToListAsync(ct);
        var socialLinks = await db.SocialLinks.AsNoTracking().OrderBy(s => s.SortOrder).ThenBy(s => s.Platform).ToListAsync(ct);
        return new BusinessContent(settings, locations, socialLinks);
    }

    async Task<IReadOnlyList<Vehicle>> IAdminCatalogService.GetVehiclesAsync(CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.Vehicles.AsNoTracking().Include(v => v.Photos.OrderBy(p => p.SortOrder))
            .Include(v => v.Units.Where(unit => unit.IsActive).OrderBy(unit => unit.Plate))
            .AsSplitQuery().OrderBy(v => v.SortOrder).ThenBy(v => v.Name).ToListAsync(ct);
    }

    public async Task<Vehicle?> GetVehicleAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.Vehicles.AsNoTracking().Include(v => v.Photos.OrderBy(p => p.SortOrder))
            .Include(v => v.Units.Where(unit => unit.IsActive).OrderBy(unit => unit.Plate))
            .AsSplitQuery().SingleOrDefaultAsync(v => v.Id == id, ct);
    }

    public async Task<Guid> SaveVehicleAsync(Vehicle vehicle, CancellationToken ct = default)
    {
        vehicle.Name = Clean(vehicle.Name);
        vehicle.Brand = Clean(vehicle.Brand);
        vehicle.Model = Clean(vehicle.Model);
        vehicle.Description = Clean(vehicle.Description);
        vehicle.Transmission = Clean(vehicle.Transmission);
        vehicle.Drivetrain = Clean(vehicle.Drivetrain);
        vehicle.Fuel = Clean(vehicle.Fuel);
        foreach (var unit in vehicle.Units.Where(unit => unit.IsActive))
        {
            unit.Plate = Clean(unit.Plate).ToUpperInvariant();
            unit.NormalizedPlate = VehiclePlatePolicy.Normalize(unit.Plate);
            unit.VehicleId = vehicle.Id;
        }
        vehicle.Slug = CreateSlug(string.IsNullOrWhiteSpace(vehicle.Slug) ? vehicle.Name : vehicle.Slug);
        Validate(vehicle);
        if (string.IsNullOrWhiteSpace(vehicle.Slug))
            throw new CatalogValidationException("El vehículo necesita un enlace válido.");

        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await RentalVehicleLock.AcquireAsync(db, vehicle.Id, ct);
        if (!await db.Categories.AnyAsync(c => c.Id == vehicle.CategoryId, ct))
            throw new CatalogValidationException("Selecciona una categoría existente.");
        if (await db.Vehicles.AnyAsync(v => v.Id != vehicle.Id && v.Slug == vehicle.Slug, ct))
            throw new CatalogValidationException("Ya existe un vehículo con ese enlace. Utiliza otro nombre o enlace.");
        if (vehicle.IsPublished && !await db.VehiclePhotos.AnyAsync(p => p.VehicleId == vehicle.Id, ct))
            throw new CatalogValidationException("Guarda el vehículo como borrador y agrega una fotografía antes de publicarlo.");

        var existing = await db.Vehicles.Include(v => v.Units).SingleOrDefaultAsync(v => v.Id == vehicle.Id, ct);
        await ValidateUnitOwnershipAsync(db, vehicle, ct);
        if (existing is null)
        {
            // Images are attached only through AddPhotoAsync after storage validation.
            vehicle.Photos = [];
            vehicle.Units = vehicle.Units.Where(unit => unit.IsActive).ToList();
            db.Vehicles.Add(vehicle);
        }
        else
        {
            if (vehicle.Quantity < existing.Quantity)
                await ValidateQuantityReductionAsync(db, vehicle, ct);
            db.Entry(existing).CurrentValues.SetValues(vehicle);
            await UpdateUnitsAsync(db, existing, vehicle.Units.Where(unit => unit.IsActive).ToArray(), ct);
        }
        await SaveChangesAsync(db, ct);
        await transaction.CommitAsync(ct);
        return vehicle.Id;
    }

    private static async Task ValidateUnitOwnershipAsync(RentalsDbContext db, Vehicle vehicle, CancellationToken ct)
    {
        var units = vehicle.Units.Where(unit => unit.IsActive).ToArray();
        var ids = units.Select(unit => unit.Id).ToArray();
        var plates = units.Select(unit => unit.NormalizedPlate).ToArray();
        if (await db.VehicleUnits.AnyAsync(unit => unit.VehicleId != vehicle.Id && ids.Contains(unit.Id), ct))
            throw new CatalogValidationException(VehiclePlateText.Get("UnitsChanged"));
        if (await db.VehicleUnits.AnyAsync(unit => unit.VehicleId != vehicle.Id && plates.Contains(unit.NormalizedPlate), ct))
            throw new CatalogValidationException(VehiclePlateText.Get("PlateDuplicate"));
    }

    private static async Task UpdateUnitsAsync(RentalsDbContext db, Vehicle vehicle,
        IReadOnlyList<VehicleUnit> submittedUnits, CancellationToken ct)
    {
        var retainedIds = new HashSet<Guid>();
        var changedUnits = new List<VehicleUnit>();
        foreach (var submitted in submittedUnits)
        {
            var stored = vehicle.Units.SingleOrDefault(unit => unit.Id == submitted.Id)
                ?? vehicle.Units.SingleOrDefault(unit => !unit.IsActive && unit.NormalizedPlate == submitted.NormalizedPlate);
            if (stored is null)
            {
                stored = new VehicleUnit { Id = submitted.Id, VehicleId = vehicle.Id };
                vehicle.Units.Add(stored);
                // A new unit already has a GUID; collection discovery alone can mark it as Modified.
                db.VehicleUnits.Add(stored);
            }
            // Reactivating a retired plate keeps its physical identity in the editor too.
            submitted.Id = stored.Id;
            if (!retainedIds.Add(stored.Id))
                throw new CatalogValidationException(VehiclePlateText.Get("UnitsChanged"));
            if (stored.IsActive && stored.Plate != submitted.Plate)
                changedUnits.Add(stored);
            stored.Plate = submitted.Plate;
            stored.NormalizedPlate = submitted.NormalizedPlate;
            stored.IsActive = true;
        }

        foreach (var removed in vehicle.Units.Where(unit => unit.IsActive && !retainedIds.Contains(unit.Id)))
        {
            changedUnits.Add(removed);
            removed.IsActive = false;
        }
        var changedIds = changedUnits.Select(unit => unit.Id).ToArray();
        var today = BusinessCalendar.Today.ToDateTime(TimeOnly.MinValue);
        if (changedIds.Length > 0 && await db.RentalServices.AnyAsync(rental => rental.Status == RentalStatuses.Confirmed
            && rental.ReturnAt > today && rental.VehicleUnitId.HasValue && changedIds.Contains(rental.VehicleUnitId.Value), ct))
            throw new CatalogValidationException(VehiclePlateText.Get("UnitCommitted"));

        var activePlates = vehicle.Units.Where(unit => unit.IsActive).Select(unit => unit.NormalizedPlate).ToHashSet(StringComparer.Ordinal);
        if (vehicle.Units.Any(unit => !unit.IsActive && activePlates.Contains(unit.NormalizedPlate)))
            throw new CatalogValidationException(VehiclePlateText.Get("PlateDuplicate"));
    }

    private static async Task ValidateQuantityReductionAsync(RentalsDbContext db, Vehicle vehicle, CancellationToken ct)
    {
        var today = BusinessCalendar.Today.ToDateTime(TimeOnly.MinValue);
        var commitments = await db.RentalServices.AsNoTracking()
            .Where(r => r.VehicleId == vehicle.Id && r.Status == RentalStatuses.Confirmed && r.ReturnAt > today)
            .Select(r => new RentalOccupancy(r.PickupAt < today ? today : r.PickupAt, r.ReturnAt))
            .ToListAsync(ct);
        var peak = RentalCapacity.PeakOccupancy(commitments);
        if (vehicle.Quantity < peak)
            throw new CatalogValidationException(RentalManagementText.Get("QuantityBelowCommitments", peak));
    }

    public async Task DeleteVehicleAsync(Guid id, CancellationToken ct = default)
    {
        List<string> photoPaths;
        await using (var db = await contextFactory.CreateDbContextAsync(ct))
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            await RentalVehicleLock.AcquireAsync(db, id, ct);
            var vehicle = await db.Vehicles.Include(v => v.Photos).SingleOrDefaultAsync(v => v.Id == id, ct);
            if (vehicle is null) return;
            if (await db.RentalServices.AnyAsync(rental => rental.VehicleId == id, ct))
                throw new CatalogValidationException(VehiclePlateText.Get("DeleteVehicleWithRentals"));
            photoPaths = vehicle.Photos.Select(photo => photo.Path).ToList();
            db.Vehicles.Remove(vehicle);
            await SaveChangesAsync(db, ct);
            await transaction.CommitAsync(ct);
        }

        // Catalogue removal is complete even when the physical files cannot be cleaned up.
        foreach (var path in photoPaths)
            await images.TryDeleteAsync(path, ct);
    }

    public async Task<Guid> SaveCategoryAsync(Category category, CancellationToken ct = default)
    {
        category.Name = Clean(category.Name);
        category.Slug = CreateSlug(string.IsNullOrWhiteSpace(category.Slug) ? category.Name : category.Slug);
        Validate(category);
        if (string.IsNullOrEmpty(category.Slug))
            throw new CatalogValidationException("La categoría necesita un enlace válido.");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        if (await db.Categories.AnyAsync(c => c.Id != category.Id && c.Slug == category.Slug, ct))
            throw new CatalogValidationException("Ya existe una categoría con ese enlace.");
        var existing = await db.Categories.SingleOrDefaultAsync(c => c.Id == category.Id, ct);
        if (existing is null) db.Categories.Add(category);
        else db.Entry(existing).CurrentValues.SetValues(category);
        await SaveChangesAsync(db, ct);
        return category.Id;
    }

    public async Task DeleteCategoryAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        if (await db.Vehicles.AnyAsync(v => v.CategoryId == id, ct))
            throw new CatalogValidationException("Esta categoría tiene vehículos. Asígnales otra categoría antes de eliminarla.");
        await db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync(ct);
    }

    public async Task SaveBusinessSettingsAsync(BusinessSettings settings, CancellationToken ct = default)
    {
        settings.Id = 1;
        settings.Name = Clean(settings.Name);
        settings.Tagline = Clean(settings.Tagline);
        settings.Description = Clean(settings.Description);
        settings.Email = Clean(settings.Email);
        settings.Phone = Clean(settings.Phone);
        settings.WhatsAppNumber = Clean(settings.WhatsAppNumber);
        settings.OpeningHours = Clean(settings.OpeningHours);
        settings.LogoPath = Clean(settings.LogoPath);
        Validate(settings);
        var currentYear = BusinessCalendar.CurrentYear;
        settings.YearsInBusiness = settings.GetYearsInBusiness(currentYear);
        settings.YearsInBusinessReferenceYear = currentYear;
        Validate(settings);
        if (!string.IsNullOrEmpty(settings.LogoPath) && !IsSafeLogoPath(settings.LogoPath))
            throw new CatalogValidationException("Selecciona un logotipo almacenado en la aplicación.");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var existing = await db.BusinessSettings.SingleAsync(ct);
        db.Entry(existing).CurrentValues.SetValues(settings);
        await SaveChangesAsync(db, ct);
    }

    public async Task<Guid> SaveLocationAsync(Location location, CancellationToken ct = default)
    {
        location.Name = Clean(location.Name);
        location.Address = Clean(location.Address);
        location.Phone = Clean(location.Phone);
        location.MapUrl = Clean(location.MapUrl);
        Validate(location);
        ValidateWebUrl(location.MapUrl, optional: true);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if (location.IsPrimary)
            await db.Locations.Where(l => l.Id != location.Id && l.IsPrimary).ExecuteUpdateAsync(p => p.SetProperty(l => l.IsPrimary, false), ct);
        var existing = await db.Locations.SingleOrDefaultAsync(l => l.Id == location.Id, ct);
        if (existing is null) db.Locations.Add(location);
        else db.Entry(existing).CurrentValues.SetValues(location);
        await SaveChangesAsync(db, ct);
        await transaction.CommitAsync(ct);
        return location.Id;
    }

    public async Task DeleteLocationAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.Locations.Where(l => l.Id == id).ExecuteDeleteAsync(ct);
    }

    public async Task<Guid> SaveSocialLinkAsync(SocialLink link, CancellationToken ct = default)
    {
        link.Platform = Clean(link.Platform);
        link.Url = Clean(link.Url);
        Validate(link);
        ValidateWebUrl(link.Url);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var existing = await db.SocialLinks.SingleOrDefaultAsync(s => s.Id == link.Id, ct);
        if (existing is null) db.SocialLinks.Add(link);
        else db.Entry(existing).CurrentValues.SetValues(link);
        await SaveChangesAsync(db, ct);
        return link.Id;
    }

    public async Task DeleteSocialLinkAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.SocialLinks.Where(s => s.Id == id).ExecuteDeleteAsync(ct);
    }

    public async Task<Guid> AddPhotoAsync(Guid vehicleId, string path, string altText, CancellationToken ct = default)
    {
        if (!await images.ExistsAsync(path, ct))
            throw new CatalogValidationException("La fotografía no se encuentra en el almacenamiento Amazon S3 del sitio.");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var vehicle = await db.Vehicles.SingleOrDefaultAsync(v => v.Id == vehicleId, ct)
            ?? throw new CatalogValidationException("Guarda el vehículo antes de agregar fotografías.");
        var count = await db.VehiclePhotos.CountAsync(p => p.VehicleId == vehicleId, ct);
        if (count >= images.MaximumImagesPerVehicle)
            throw new CatalogValidationException($"Puedes agregar como máximo {images.MaximumImagesPerVehicle} fotografías por vehículo.");
        if (await db.VehiclePhotos.AnyAsync(p => p.Path == path, ct))
            throw new CatalogValidationException("Esta fotografía ya está asociada a un vehículo.");
        altText = Clean(altText);
        if (altText.Length > 200)
            throw new CatalogValidationException("La descripción de la fotografía debe tener como máximo 200 caracteres.");
        var maximumOrder = await db.VehiclePhotos.Where(p => p.VehicleId == vehicleId).MaxAsync(p => (int?)p.SortOrder, ct) ?? -1;
        var photo = new VehiclePhoto { VehicleId = vehicleId, Path = path, AltText = string.IsNullOrEmpty(altText) ? vehicle.Name : altText, SortOrder = maximumOrder + 1 };
        db.VehiclePhotos.Add(photo);
        await SaveChangesAsync(db, ct);
        await transaction.CommitAsync(ct);
        return photo.Id;
    }

    public async Task DeletePhotoAsync(Guid photoId, CancellationToken ct = default)
    {
        string photoPath;
        await using (var db = await contextFactory.CreateDbContextAsync(ct))
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            var photo = await db.VehiclePhotos.SingleOrDefaultAsync(p => p.Id == photoId, ct);
            if (photo is null) return;
            var vehicle = await db.Vehicles.SingleAsync(v => v.Id == photo.VehicleId, ct);
            if (vehicle.IsPublished && await db.VehiclePhotos.CountAsync(p => p.VehicleId == vehicle.Id, ct) == 1)
                throw new CatalogValidationException("Oculta el vehículo o agrega otra fotografía antes de eliminar su única imagen.");
            photoPath = photo.Path;
            db.VehiclePhotos.Remove(photo);
            await SaveChangesAsync(db, ct);
            await transaction.CommitAsync(ct);
        }

        await images.TryDeleteAsync(photoPath, ct);
    }

    public async Task UpdatePhotoAltTextAsync(Guid photoId, string altText, CancellationToken ct = default)
    {
        altText = Clean(altText);
        if (string.IsNullOrEmpty(altText) || altText.Length > 200)
            throw new CatalogValidationException("Describe la fotografía utilizando entre 1 y 200 caracteres.");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var photo = await db.VehiclePhotos.SingleOrDefaultAsync(p => p.Id == photoId, ct)
            ?? throw new CatalogValidationException("La fotografía ya no existe. Recarga el vehículo.");
        photo.AltText = altText;
        await SaveChangesAsync(db, ct);
    }

    public async Task ReorderPhotosAsync(Guid vehicleId, IReadOnlyList<Guid> photoIds, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var photos = await db.VehiclePhotos.Where(p => p.VehicleId == vehicleId).ToListAsync(ct);
        if (photos.Count != photoIds.Count || photoIds.Distinct().Count() != photoIds.Count || photos.Any(p => !photoIds.Contains(p.Id)))
            throw new CatalogValidationException("La lista de fotografías cambió. Recarga la ficha e intenta nuevamente.");
        for (var index = 0; index < photoIds.Count; index++)
            photos.Single(p => p.Id == photoIds[index]).SortOrder = index;
        await SaveChangesAsync(db, ct);
    }

    private static string NormalizeCurrency(string? currency, BusinessSettings settings) =>
        string.Equals(currency, "NIO", StringComparison.OrdinalIgnoreCase) && settings.NioEnabled ? "NIO" :
        settings.UsdEnabled ? "USD" : "NIO";

    private static string NormalizePeriod(string? period, BusinessSettings settings) =>
        string.Equals(period, "hour", StringComparison.OrdinalIgnoreCase) && settings.HourlyRentalEnabled ? "hour" :
        settings.DailyRentalEnabled ? "day" : "hour";

    private static void Validate(object model)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true))
            throw new CatalogValidationException(string.Join(" ", results.Select(result => result.ErrorMessage)));
    }

    private static void ValidateWebUrl(string value, bool optional = false)
    {
        if (optional && string.IsNullOrEmpty(value)) return;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(uri.UserInfo))
            throw new CatalogValidationException("Utiliza un enlace completo que comience con https:// o http://.");
    }

    private bool IsSafeLogoPath(string path) => images.IsStoredImagePath(path) ||
        (path.StartsWith("/images/", StringComparison.Ordinal) && !path.Contains("..", StringComparison.Ordinal) && !path.Contains('?') && !path.Contains('#') && !path.Contains('\\'));

    private static string Clean(string? value) => value?.Trim() ?? string.Empty;

    private static string CreateSlug(string text)
    {
        var builder = new StringBuilder();
        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark) continue;
            var lower = char.ToLowerInvariant(character);
            if (lower is >= 'a' and <= 'z' or >= '0' and <= '9') builder.Append(lower);
            else if (builder.Length > 0 && builder[^1] != '-') builder.Append('-');
        }
        return builder.ToString().Trim('-');
    }

    private static async Task SaveChangesAsync(RentalsDbContext db, CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException exception) when (exception.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 } sqlException
            && sqlException.Message.Contains("IX_VehicleUnits_NormalizedPlate", StringComparison.Ordinal))
        {
            throw new CatalogValidationException(VehiclePlateText.Get("PlateDuplicate"));
        }
        catch (DbUpdateException exception) when (exception.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 or 547 })
        {
            throw new CatalogValidationException("El registro cambió o entra en conflicto con otro. Recarga la página y revisa los datos.");
        }
    }
}

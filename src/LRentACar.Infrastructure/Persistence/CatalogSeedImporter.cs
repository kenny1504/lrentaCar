using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using LRentACar.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

/// <summary>Explicit, repeatable import of the business's confirmed source catalogue.</summary>
public sealed class CatalogSeedImporter(
    IDbContextFactory<RentalsDbContext> contextFactory,
    ImageStorageService images,
    ILogger<CatalogSeedImporter> logger)
{
    private const string SourceHost = "lrentacarni2023.web.app";
    private static readonly HttpClient SourceClient = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    }) { Timeout = TimeSpan.FromSeconds(30) };
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true
    };

    public async Task<CatalogSeedImportResult> ImportAsync(string manifestPath, CancellationToken ct = default)
    {
        var manifest = await ReadManifestAsync(manifestPath, ct);
        ValidateManifest(manifest);
        await ValidateTargetAsync(manifest, ct);
        var created = 0;
        var completed = 0;
        var skipped = 0;
        var uploaded = 0;

        for (var index = 0; index < manifest.Vehicles.Count; index++)
        {
            ct.ThrowIfCancellationRequested();
            var item = manifest.Vehicles[index];
            var start = await StartVehicleAsync(item, index, ct);
            if (start == ImportStart.Skip)
            {
                skipped++;
                continue;
            }
            if (start == ImportStart.Created) created++;
            foreach (var photo in item.Photos)
                if (await ImportPhotoAsync(item, photo, ct)) uploaded++;
            await CompleteVehicleAsync(item, index, ct);
            completed++;
            logger.LogInformation("Semilla de catálogo: vehículo {VehicleId} completado con {PhotoCount} fotografías.", item.Id, item.Photos.Count);
            if (item.DepositPending)
                logger.LogWarning("Semilla de catálogo: depósito USD pendiente para vehículo {VehicleId}; sus reservas se rechazan hasta configurarlo en administración.", item.Id);
        }

        return new CatalogSeedImportResult(created, completed, skipped, uploaded);
    }

    private static async Task<CatalogSeedManifest> ReadManifestAsync(string path, CancellationToken ct)
    {
        if (!File.Exists(path) || new FileInfo(path).Length > 1024 * 1024)
            throw new CatalogValidationException("El manifiesto del catálogo no existe o supera 1 MB.");
        await using var stream = File.OpenRead(path);
        try
        {
            return await JsonSerializer.DeserializeAsync<CatalogSeedManifest>(stream, JsonOptions, ct)
                ?? throw new CatalogValidationException("El manifiesto del catálogo está vacío.");
        }
        catch (JsonException exception)
        {
            throw new CatalogValidationException("El manifiesto del catálogo no cumple el formato JSON esperado.", exception);
        }
    }

    private void ValidateManifest(CatalogSeedManifest manifest)
    {
        if (manifest.SchemaVersion != 1 || !IsSourceUri(manifest.SourceUrl, out _) || manifest.Vehicles.Count is < 1 or > 250)
            throw new CatalogValidationException("El manifiesto requiere versión 1, la fuente HTTPS autorizada y entre 1 y 250 vehículos.");
        if (manifest.Vehicles.Any(item => item.Id == Guid.Empty) || manifest.Vehicles.Select(item => item.Id).Distinct().Count() != manifest.Vehicles.Count ||
            manifest.Vehicles.Select(item => item.Slug).Distinct(StringComparer.OrdinalIgnoreCase).Count() != manifest.Vehicles.Count)
            throw new CatalogValidationException("El manifiesto contiene identificadores o enlaces de vehículos duplicados.");

        var allPhotos = manifest.Vehicles.SelectMany(item => item.Photos).ToList();
        if (allPhotos.Select(photo => photo.Id).Distinct().Count() != allPhotos.Count)
            throw new CatalogValidationException("Los identificadores de fotografías deben ser únicos en el manifiesto.");
        foreach (var item in manifest.Vehicles)
        {
            if (string.IsNullOrWhiteSpace(item.CategorySlug) || !IsSlug(item.Slug) || item.Photos.Count < 1 || item.Photos.Count > images.MaximumImagesPerVehicle)
                throw new CatalogValidationException("Cada vehículo necesita categoría, enlace válido y una galería dentro del límite permitido.");
            var vehicle = ToVehicle(item, Guid.NewGuid(), 0);
            ValidateVehicle(vehicle, item.DepositPending);
            if (item.Photos.Select(photo => photo.SourceUrl).Distinct(StringComparer.Ordinal).Count() != item.Photos.Count)
                throw new CatalogValidationException("La galería no puede repetir una URL de origen.");
            foreach (var photo in item.Photos)
            {
                if (photo.Id == Guid.Empty || !IsSourceUri(photo.SourceUrl, out var source) ||
                    Path.GetExtension(source.AbsolutePath).ToLowerInvariant() is not (".jpg" or ".jpeg" or ".png" or ".webp") ||
                    string.IsNullOrWhiteSpace(photo.AltText) || photo.AltText.Length > 200)
                    throw new CatalogValidationException("Cada fotografía necesita identificador, imagen HTTPS del sitio autorizado y texto alternativo de hasta 200 caracteres.");
            }
        }
    }

    private async Task ValidateTargetAsync(CatalogSeedManifest manifest, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.Database.OpenConnectionAsync(ct);
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.CommandText = "SELECT DB_NAME()";
        if (!string.Equals(await command.ExecuteScalarAsync(ct) as string, "rentacar", StringComparison.OrdinalIgnoreCase))
            throw new CatalogValidationException("La semilla solo puede ejecutarse sobre la base de datos rentacar.");
        var categories = await db.Categories.Select(category => category.Slug).ToListAsync(ct);
        if (manifest.Vehicles.Any(item => !categories.Contains(item.CategorySlug, StringComparer.Ordinal)))
            throw new CatalogValidationException("El manifiesto utiliza una categoría que todavía no existe en rentacar.");
    }

    private async Task<ImportStart> StartVehicleAsync(CatalogSeedVehicle item, int sortOrder, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var import = await db.CatalogSeedImports.SingleOrDefaultAsync(entry => entry.VehicleId == item.Id, ct);
        if (import?.Completed == true) return ImportStart.Skip;
        var vehicle = await db.Vehicles.SingleOrDefaultAsync(existing => existing.Id == item.Id, ct);
        var categoryId = await db.Categories.Where(category => category.Slug == item.CategorySlug).Select(category => category.Id).SingleAsync(ct);
        if (import is not null)
        {
            // An operator's changes or deletion take precedence over a previously interrupted import.
            if (vehicle is null || !SameMetadata(vehicle, ToVehicle(item, categoryId, sortOrder)) || vehicle.IsPublished)
            {
                import.Completed = true;
                await db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return ImportStart.Skip;
            }
            return ImportStart.Resume;
        }
        if (vehicle is not null || await db.Vehicles.AnyAsync(existing => existing.Slug == item.Slug, ct))
            return ImportStart.Skip;

        vehicle = ToVehicle(item, categoryId, sortOrder);
        ValidateVehicle(vehicle, item.DepositPending);
        db.Vehicles.Add(vehicle);
        db.CatalogSeedImports.Add(new CatalogSeedImport { VehicleId = item.Id, CreatedAtUtc = DateTimeOffset.UtcNow });
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ImportStart.Created;
    }

    private async Task<bool> ImportPhotoAsync(CatalogSeedVehicle item, CatalogSeedPhoto photo, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var existing = await db.VehiclePhotos.SingleOrDefaultAsync(stored => stored.Id == photo.Id, ct);
        if (existing is not null)
        {
            if (existing.VehicleId != item.Id)
                throw new CatalogValidationException("Una fotografía de la semilla está asociada a otro vehículo.");
            return false;
        }
        if (await db.VehiclePhotos.CountAsync(existing => existing.VehicleId == item.Id, ct) >= images.MaximumImagesPerVehicle)
            throw new CatalogValidationException("La galería del vehículo alcanzó el límite de fotografías.");

        using var response = await SourceClient.GetAsync(photo.SourceUrl, HttpCompletionOption.ResponseHeadersRead, ct);
        if (response.StatusCode != HttpStatusCode.OK)
            throw new CatalogValidationException("No se pudo descargar la fotografía original del catálogo. No se permiten redirecciones.");
        if (response.Content.Headers.ContentLength > images.MaximumFileSizeBytes)
            throw new CatalogValidationException("La fotografía original supera el tamaño máximo permitido.");
        await using var content = await response.Content.ReadAsStreamAsync(ct);
        var originalName = Path.GetFileName(new Uri(photo.SourceUrl).AbsolutePath);
        var path = await images.SaveAsync(content, originalName, response.Content.Headers.ContentType?.MediaType, ct);
        try
        {
            if (!await images.ExistsAsync(path, ct))
                throw new CatalogValidationException("La imagen cargada no se pudo comprobar en Amazon S3.");
            db.VehiclePhotos.Add(new VehiclePhoto
            {
                Id = photo.Id, VehicleId = item.Id, Path = path, AltText = photo.AltText,
                SortOrder = item.Photos.IndexOf(photo)
            });
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch
        {
            await images.TryDeleteAsync(path, CancellationToken.None);
            throw;
        }
    }

    private async Task CompleteVehicleAsync(CatalogSeedVehicle item, int sortOrder, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var vehicle = await db.Vehicles.Include(existing => existing.Photos).SingleAsync(existing => existing.Id == item.Id, ct);
        var import = await db.CatalogSeedImports.SingleAsync(entry => entry.VehicleId == item.Id, ct);
        if (item.Photos.Any(photo => !vehicle.Photos.Any(existing => existing.Id == photo.Id)))
            throw new CatalogValidationException("La galería de la semilla quedó incompleta; vuelve a ejecutar la importación para reanudarla.");
        if (SameMetadata(vehicle, ToVehicle(item, vehicle.CategoryId, sortOrder)))
            vehicle.IsPublished = true;
        import.Completed = true;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    private static bool SameMetadata(Vehicle current, Vehicle source) =>
        current.Name == source.Name && current.Slug == source.Slug && current.Brand == source.Brand && current.Model == source.Model &&
        current.Year == source.Year && current.MileageKm == source.MileageKm && current.CategoryId == source.CategoryId && current.MinimumRentalDays == source.MinimumRentalDays &&
        current.DepositUsd == source.DepositUsd &&
        current.Transmission == source.Transmission && current.Drivetrain == source.Drivetrain && current.Fuel == source.Fuel &&
        current.Seats == source.Seats && current.Luggage == source.Luggage && current.AirConditioning == source.AirConditioning &&
        current.Description == source.Description && current.DailyUsd == source.DailyUsd && current.DailyNio == source.DailyNio &&
        current.HourlyUsd == source.HourlyUsd && current.HourlyNio == source.HourlyNio && current.SortOrder == source.SortOrder;

    private static Vehicle ToVehicle(CatalogSeedVehicle source, Guid categoryId, int sortOrder) => new()
    {
        Id = source.Id, Name = source.Name, Slug = source.Slug, Brand = source.Brand, Model = source.Model,
        Year = source.Year, MileageKm = source.MileageKm, CategoryId = categoryId, MinimumRentalDays = source.MinimumRentalDays, DepositUsd = source.DepositUsd,
        Transmission = source.Transmission ?? string.Empty, Drivetrain = source.Drivetrain ?? string.Empty,
        Fuel = source.Fuel ?? string.Empty, Seats = source.Seats, Luggage = source.Luggage,
        AirConditioning = source.AirConditioning, Description = source.Description,
        DailyUsd = source.DailyUsd, DailyNio = source.DailyNio, HourlyUsd = source.HourlyUsd, HourlyNio = source.HourlyNio,
        SortOrder = sortOrder, IsPublished = false
    };

    private static void ValidateVehicle(Vehicle vehicle, bool depositPending)
    {
        if (depositPending == vehicle.DepositUsd.HasValue)
            throw new CatalogValidationException(RentalPolicyText.SeedDepositState);
        var context = new ValidationContext(vehicle);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(vehicle, context, results, validateAllProperties: true);
        if (depositPending)
        {
            results.RemoveAll(result => result.ErrorMessage == RentalPolicyText.DepositRequired &&
                result.MemberNames.SequenceEqual([nameof(Vehicle.DepositUsd)]));
            // DataAnnotations skips object-level validation after a required-property failure.
            results.AddRange(vehicle.Validate(context));
        }
        // The authorized historical source contains no plates. Preserve that unknown state;
        // completing plates remains mandatory when an administrator edits the vehicle.
        results.RemoveAll(result => result.MemberNames.SequenceEqual([nameof(Vehicle.Units)]));
        if (results.Count > 0)
            throw new CatalogValidationException(string.Join(" ", results.Select(result => result.ErrorMessage)));
    }

    private static bool IsSourceUri(string value, out Uri uri)
    {
        uri = null!;
        if (string.IsNullOrWhiteSpace(value) || value.Any(character => char.IsControl(character) || char.IsWhiteSpace(character)) ||
            !Uri.TryCreate(value, UriKind.Absolute, out var candidate) || candidate.Scheme != Uri.UriSchemeHttps ||
            !candidate.IsDefaultPort || !string.Equals(candidate.Host, SourceHost, StringComparison.OrdinalIgnoreCase) ||
            !string.IsNullOrEmpty(candidate.UserInfo) || !string.IsNullOrEmpty(candidate.Fragment)) return false;
        uri = candidate;
        return true;
    }

    private static bool IsSlug(string value) => !string.IsNullOrWhiteSpace(value) && value.Length <= 160 &&
        value.All(character => character is >= 'a' and <= 'z' or >= '0' and <= '9' or '-');

    private enum ImportStart { Skip, Created, Resume }
}

public sealed record CatalogSeedImportResult(int CreatedVehicles, int CompletedVehicles, int SkippedVehicles, int UploadedPhotos);

public sealed class CatalogSeedImport
{
    public Guid VehicleId { get; set; }
    public bool Completed { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

public sealed class CatalogSeedManifest
{
    public int SchemaVersion { get; set; }
    public string SourceUrl { get; set; } = string.Empty;
    public List<CatalogSeedVehicle> Vehicles { get; set; } = [];
}

public sealed class CatalogSeedVehicle
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public int? MileageKm { get; set; }
    public int? MinimumRentalDays { get; set; }
    public decimal? DepositUsd { get; set; }
    public bool DepositPending { get; set; }
    public string CategorySlug { get; set; } = string.Empty;
    public string? Transmission { get; set; }
    public string? Drivetrain { get; set; }
    public string? Fuel { get; set; }
    public int? Seats { get; set; }
    public int? Luggage { get; set; }
    public bool? AirConditioning { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal? DailyUsd { get; set; }
    public decimal? DailyNio { get; set; }
    public decimal? HourlyUsd { get; set; }
    public decimal? HourlyNio { get; set; }
    public List<CatalogSeedPhoto> Photos { get; set; } = [];
}

public sealed class CatalogSeedPhoto
{
    public Guid Id { get; set; }
    public string SourceUrl { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
}

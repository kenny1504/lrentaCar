using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using LRentACar.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

/// <summary>Explicit, resumable initial editorial import; never runs during normal startup.</summary>
public sealed class ExploreSeedImporter(
    IDbContextFactory<RentalsDbContext> contextFactory,
    ImageStorageService images,
    IConfiguration configuration,
    ILogger<ExploreSeedImporter> logger)
{
    private static readonly HttpClient SourceClient = CreateSourceClient();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true
    };

    public async Task<ExploreSeedResult> ImportAsync(string manifestPath, CancellationToken ct = default)
    {
        var manifest = await ReadAsync(manifestPath, ct);
        Validate(manifest);
        var sourceDirectory = ReadSourceDirectory();
        if (sourceDirectory is not null) ValidateStagingFiles(manifest, sourceDirectory);
        await using var guard = await contextFactory.CreateDbContextAsync(ct);
        await guard.Database.OpenConnectionAsync(ct);
        await using var command = guard.Database.GetDbConnection().CreateCommand();
        command.CommandText = "IF DB_NAME() <> N'rentacar' THROW 50001, 'Explore requires rentacar.', 1; DECLARE @result int; EXEC @result=sys.sp_getapplock @Resource=N'LRentACar.ExploreSeed', @LockMode='Exclusive', @LockOwner='Session', @LockTimeout=0; SELECT @result;";
        if (Convert.ToInt32(await command.ExecuteScalarAsync(ct)) < 0)
            throw new CatalogValidationException("Ya hay una importación de Explorar en curso.");
        var created = 0; var completed = 0; var skipped = 0; var uploaded = 0;
        try
        {
            foreach (var item in manifest.Places)
            {
                var state = await StartAsync(item, ct);
                if (state == ImportState.Skip) { skipped++; continue; }
                if (state == ImportState.Created) created++;
                foreach (var photo in item.Photos)
                    if (await ImportPhotoAsync(item, photo, sourceDirectory, ct)) uploaded++;
                if (await CompleteAsync(item, ct))
                {
                    completed++;
                    logger.LogInformation("Explorar: lugar {PlaceId} completado con {Count} fotografías.", item.Id, item.Photos.Count);
                }
                else skipped++;
            }
        }
        finally
        {
            command.CommandText = "EXEC sys.sp_releaseapplock @Resource=N'LRentACar.ExploreSeed', @LockOwner='Session';";
            try { await command.ExecuteNonQueryAsync(CancellationToken.None); }
            catch (Exception exception) when (exception is System.Data.Common.DbException or InvalidOperationException)
            {
                // Disposing the owning connection also releases its session lock. A release failure
                // must not hide the actual download/upload/database error from the operator.
                logger.LogWarning("Explorar: no se confirmó la liberación explícita del bloqueo. Tipo {ErrorType}.", exception.GetType().Name);
            }
        }
        return new ExploreSeedResult(created, completed, skipped, uploaded);
    }

    private static async Task<ExploreSeedManifest> ReadAsync(string path, CancellationToken ct)
    {
        if (!File.Exists(path) || new FileInfo(path).Length > 2 * 1024 * 1024)
            throw new CatalogValidationException("El manifiesto de Explorar no existe o supera 2 MB.");
        await using var stream = File.OpenRead(path);
        try
        {
            return await JsonSerializer.DeserializeAsync<ExploreSeedManifest>(stream, JsonOptions, ct)
                ?? throw new CatalogValidationException("El manifiesto de Explorar está vacío.");
        }
        catch (JsonException exception)
        {
            throw new CatalogValidationException("El manifiesto de Explorar no tiene un formato JSON válido.", exception);
        }
    }

    private static void Validate(ExploreSeedManifest manifest)
    {
        if (manifest.SchemaVersion != 1 || manifest.Places.Count is < 10 or > 100)
            throw new CatalogValidationException("Explorar requiere un manifiesto versión 1 con al menos 10 lugares.");
        if (manifest.Places.Select(p => p.Id).Distinct().Count() != manifest.Places.Count ||
            manifest.Places.Select(p => p.Slug).Distinct(StringComparer.OrdinalIgnoreCase).Count() != manifest.Places.Count)
            throw new CatalogValidationException("El manifiesto repite lugares o enlaces.");
        var photos = manifest.Places.SelectMany(p => p.Photos).ToList();
        if (photos.Select(p => p.Id).Distinct().Count() != photos.Count || photos.Select(p => p.Url).Distinct().Count() != photos.Count)
            throw new CatalogValidationException("Cada fotografía del manifiesto debe ser distinta.");
        foreach (var item in manifest.Places)
        {
            if (item.Id == Guid.Empty || item.Slug.Length == 0 || item.Slug.Any(c => !(c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-')) ||
                item.Photos.Count is < ExploreLimits.MinimumPublishedPhotos or > ExploreLimits.MaximumPhotos ||
                new[] { item.TitleEn, item.SummaryEn, item.BodyEn, item.ActivitiesEn }.Any(string.IsNullOrWhiteSpace) || !IsHttps(item.ContentSourceUrl))
                throw new CatalogValidationException("Cada lugar necesita enlace válido, traducción y al menos tres fotos.");
            ValidateObject(item.ToPlace());
            foreach (var photo in item.Photos)
            {
                if (photo.Id == Guid.Empty || !Uri.TryCreate(photo.Url, UriKind.Absolute, out var uri) ||
                    uri.Scheme != "https" || !IsPhotoSource(uri) || !uri.IsDefaultPort ||
                    !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment) ||
                    new[] { photo.AltEs, photo.AltEn, photo.Attribution, photo.SourceUrl, photo.License }.Any(string.IsNullOrWhiteSpace) || !IsHttps(photo.SourceUrl))
                    throw new CatalogValidationException("Las fotos de la semilla requieren una fuente fotográfica HTTPS permitida, descripción y créditos completos.");
                ValidateObject(photo.ToPhoto(item.Id, 0, photo.Url));
            }
        }
    }

    private static void ValidateObject(object value)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(value, new ValidationContext(value), results, true))
            throw new CatalogValidationException(string.Join(" ", results.Select(r => r.ErrorMessage)));
    }

    private async Task<ImportState> StartAsync(ExploreSeedPlace item, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var import = await db.ExploreSeedImports.SingleOrDefaultAsync(i => i.PlaceId == item.Id, ct);
        if (import?.Completed == true) return ImportState.Skip;
        var place = await db.ExplorePlaces.Include(p => p.Photos).SingleOrDefaultAsync(p => p.Id == item.Id, ct);
        if (import is not null)
        {
            // An administrator's edits or deletion always win over an interrupted seed.
            if (!CanContinue(place, import, item))
            {
                import.Completed = true;
                await db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return ImportState.Skip;
            }
            return ImportState.Resume;
        }
        if (place is not null || await db.ExplorePlaces.AnyAsync(p => p.Slug == item.Slug, ct))
            return ImportState.Skip;
        var createdAt = DateTimeOffset.UtcNow;
        var created = item.ToPlace();
        // Administrative saves/photo mutations update this value. This preserves even a deleted
        // seeded photo when an interrupted import is run again; a subset alone cannot detect that edit.
        created.UpdatedAtUtc = createdAt.UtcDateTime;
        db.ExplorePlaces.Add(created);
        db.ExploreSeedImports.Add(new ExploreSeedImport { PlaceId = item.Id, CreatedAtUtc = createdAt });
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return ImportState.Created;
    }

    private async Task<bool> ImportPhotoAsync(ExploreSeedPlace item, ExploreSeedPhoto photo, string? sourceDirectory, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var existing = await db.ExplorePhotos.AsNoTracking().SingleOrDefaultAsync(p => p.Id == photo.Id, ct);
        if (existing is not null)
        {
            if (existing.PlaceId != item.Id) throw new CatalogValidationException("La fotografía pertenece a otro lugar.");
            return false;
        }
        var import = await db.ExploreSeedImports.AsNoTracking().SingleAsync(entry => entry.PlaceId == item.Id, ct);
        var place = await db.ExplorePlaces.AsNoTracking().Include(entry => entry.Photos).SingleOrDefaultAsync(entry => entry.Id == item.Id, ct);
        if (import.Completed || !CanContinue(place, import, item)) return false;
        logger.LogInformation("Explorar: iniciando fotografía {PhotoId} de lugar {PlaceId}. Origen {SourceMode}.", photo.Id, item.Id, sourceDirectory is null ? "HTTPS" : "staging explícito");
        var path = await StorePhotoAsync(item, photo, sourceDirectory, ct);
        var attached = false;
        try
        {
            if (!await images.ExistsAsync(path, ct)) throw new CatalogValidationException("No se pudo verificar la fotografía en S3.");
            logger.LogInformation("Explorar: fotografía {PhotoId} cargada y verificada en Amazon S3.", photo.Id);
            // Network I/O holds no SQL locks. Recheck the editor state under the same isolation used
            // by admin changes before attaching a newly uploaded photograph.
            await using var writeDb = await contextFactory.CreateDbContextAsync(ct);
            await using var transaction = await writeDb.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var currentImport = await writeDb.ExploreSeedImports.SingleAsync(entry => entry.PlaceId == item.Id, ct);
            var current = await writeDb.ExplorePlaces.Include(entry => entry.Photos).SingleOrDefaultAsync(entry => entry.Id == item.Id, ct);
            if (currentImport.Completed) return false;
            if (!CanContinue(current, currentImport, item))
            {
                currentImport.Completed = true;
                await writeDb.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return false;
            }
            writeDb.ExplorePhotos.Add(photo.ToPhoto(item.Id, item.Photos.IndexOf(photo), path));
            await writeDb.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            attached = true;
            return true;
        }
        finally
        {
            if (!attached) await images.TryDeleteAsync(path, CancellationToken.None);
        }
    }

    private string? ReadSourceDirectory()
    {
        var configured = configuration["ExploreSeed:SourceDirectory"];
        if (configured is null) return null;
        if (string.IsNullOrWhiteSpace(configured))
            throw new CatalogValidationException("ExploreSeed:SourceDirectory debe identificar un directorio de staging existente.");
        try
        {
            var directory = Path.GetFullPath(configured);
            if (!Directory.Exists(directory))
                throw new CatalogValidationException("No existe el directorio de staging configurado para Explorar.");
            return directory;
        }
        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
        {
            throw new CatalogValidationException("La ruta de ExploreSeed:SourceDirectory no es válida.", exception);
        }
    }

    private void ValidateStagingFiles(ExploreSeedManifest manifest, string sourceDirectory)
    {
        foreach (var photo in manifest.Places.SelectMany(place => place.Photos))
        {
            // Filenames come only from validated server-side GUIDs, never URLs or manifest paths.
            var file = new FileInfo(Path.Combine(sourceDirectory, StagingFileName(photo.Id)));
            if (!file.Exists || file.Length is <= 0 || file.Length > images.MaximumFileSizeBytes)
                throw new CatalogValidationException($"El archivo de staging de la fotografía {photo.Id:N} no existe, está vacío o supera el tamaño permitido. No se utilizará HTTPS como alternativa.");
        }
    }

    private async Task<string> StorePhotoAsync(ExploreSeedPlace item, ExploreSeedPhoto photo, string? sourceDirectory, CancellationToken ct)
    {
        if (sourceDirectory is not null)
        {
            var name = StagingFileName(photo.Id);
            await using var stream = new FileStream(Path.Combine(sourceDirectory, name), FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize: 81920, options: FileOptions.Asynchronous | FileOptions.SequentialScan);
            if (stream.Length is <= 0 || stream.Length > images.MaximumFileSizeBytes)
                throw new CatalogValidationException("Una fotografía de staging está vacía o supera el tamaño permitido.");
            // Staging is an explicit import source only. Files are never served or persisted as
            // public paths; the existing service validates image bytes and always writes to S3.
            return await images.SaveAsync(stream, name, "image/jpeg", ct);
        }
        using var response = await DownloadAsync(photo.Url, ct);
        if (response.StatusCode != HttpStatusCode.OK)
            throw new CatalogValidationException($"No se pudo descargar una fotografía de {item.Slug}: HTTP {(int)response.StatusCode}. La semilla se puede reanudar.");
        if (response.Content.Headers.ContentLength > images.MaximumFileSizeBytes)
            throw new CatalogValidationException("Una fotografía supera el límite permitido por S3.");
        await using var content = await response.Content.ReadAsStreamAsync(ct);
        var mime = response.Content.Headers.ContentType?.MediaType;
        var extension = mime switch { "image/jpeg" => ".jpg", "image/png" => ".png", "image/webp" => ".webp", _ => throw new CatalogValidationException("Formato de fotografía no admitido.") };
        return await images.SaveAsync(content, photo.Id.ToString("N") + extension, mime, ct);
    }

    private static string StagingFileName(Guid photoId) => photoId.ToString("N") + ".jpg";

    private async Task<bool> CompleteAsync(ExploreSeedPlace item, CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var import = await db.ExploreSeedImports.SingleAsync(i => i.PlaceId == item.Id, ct);
        if (import.Completed) return false;
        var place = await db.ExplorePlaces.Include(p => p.Photos).SingleOrDefaultAsync(p => p.Id == item.Id, ct);
        if (!CanContinue(place, import, item))
        {
            import.Completed = true;
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return false;
        }
        if (place is null) throw new CatalogValidationException("El lugar ya no existe.");
        if (item.Photos.Any(p => !place.Photos.Any(saved => saved.Id == p.Id)))
            throw new CatalogValidationException("La galería quedó incompleta. Reanuda la importación.");
        place.IsPublished = true;
        place.UpdatedAtUtc = DateTime.UtcNow;
        import.Completed = true;
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    private static bool CanContinue(ExplorePlace? place, ExploreSeedImport import, ExploreSeedPlace item) =>
        place is not null && !place.IsPublished && place.UpdatedAtUtc == import.CreatedAtUtc.UtcDateTime &&
        SameMetadata(place, item.ToPlace()) &&
        place.Photos.All(photo => item.Photos.Any(source => SamePhoto(photo, source) && photo.SortOrder == item.Photos.IndexOf(source)));

    private static bool SameMetadata(ExplorePlace a, ExplorePlace b) =>
        a.Title == b.Title && a.TitleEn == b.TitleEn && a.Slug == b.Slug && a.Region == b.Region && a.RegionEn == b.RegionEn &&
        a.Summary == b.Summary && a.SummaryEn == b.SummaryEn && a.Body == b.Body && a.BodyEn == b.BodyEn &&
        a.Activities == b.Activities && a.ActivitiesEn == b.ActivitiesEn && a.ContentSourceUrl == b.ContentSourceUrl && a.SortOrder == b.SortOrder;

    private static bool SamePhoto(ExplorePhoto saved, ExploreSeedPhoto source) => saved.Id == source.Id &&
        saved.AltText == source.AltEs && saved.AltTextEn == source.AltEn && saved.Attribution == source.Attribution &&
        saved.SourceUrl == source.SourceUrl && saved.License == source.License;

    private static bool IsPhotoSource(Uri uri) =>
        uri.Host is "upload.wikimedia.org" or "thumb.wikimedia.org" or "images.unsplash.com" or "images.pexels.com" ||
        uri.Host == "www.flickr.com" && uri.AbsolutePath == "/photo_download.gne";

    private static bool IsHttps(string value) => !value.Any(character => char.IsWhiteSpace(character) || char.IsControl(character)) &&
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo) && uri.IsDefaultPort;

    private static HttpClient CreateSourceClient()
    {
        var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) })
        { Timeout = TimeSpan.FromSeconds(90) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("LRentACar-EditorialImport/1.0 (Nicaragua travel guide; licensed destination photographs)");
        return client;
    }
    private static async Task<HttpResponseMessage> DownloadAsync(string url, CancellationToken ct)
    {
        for (var attempt = 0; ; attempt++)
        {
            var response = await SourceClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            if (attempt >= 4 || response.StatusCode is not (HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable))
                return response;
            var requestedDelay = response.Headers.RetryAfter?.Delta ??
                (response.Headers.RetryAfter?.Date is { } date ? date - DateTimeOffset.UtcNow : TimeSpan.FromSeconds(15 * (attempt + 1)));
            response.Dispose();
            await Task.Delay(TimeSpan.FromSeconds(Math.Clamp(requestedDelay.TotalSeconds, 2, 60)), ct);
        }
    }
    private enum ImportState { Created, Resume, Skip }
}

public sealed record ExploreSeedResult(int CreatedPlaces, int CompletedPlaces, int SkippedPlaces, int UploadedPhotos);
public sealed class ExploreSeedManifest
{
    public int SchemaVersion { get; set; }
    public List<ExploreSeedPlace> Places { get; set; } = [];
}
public sealed class ExploreSeedPlace
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = "";
    public string TitleEs { get; set; } = "";
    public string TitleEn { get; set; } = "";
    public string Location { get; set; } = "";
    public string LocationEn { get; set; } = "";
    public string SummaryEs { get; set; } = "";
    public string SummaryEn { get; set; } = "";
    public string BodyEs { get; set; } = "";
    public string BodyEn { get; set; } = "";
    public string ActivitiesEs { get; set; } = "";
    public string ActivitiesEn { get; set; } = "";
    public int DisplayOrder { get; set; }
    public string ContentSourceUrl { get; set; } = "";
    public List<ExploreSeedPhoto> Photos { get; set; } = [];
    public ExplorePlace ToPlace() => new()
    {
        Id = Id, Slug = Slug, Title = TitleEs, TitleEn = TitleEn, Region = Location,
        RegionEn = string.IsNullOrWhiteSpace(LocationEn) ? Location : LocationEn,
        Summary = SummaryEs, SummaryEn = SummaryEn, Body = BodyEs, BodyEn = BodyEn,
        Activities = ActivitiesEs, ActivitiesEn = ActivitiesEn, SortOrder = DisplayOrder,
        ContentSourceUrl = ContentSourceUrl, IsPublished = false
    };
}
public sealed class ExploreSeedPhoto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = "";
    public string AltEs { get; set; } = "";
    public string AltEn { get; set; } = "";
    public string Attribution { get; set; } = "";
    public string SourceUrl { get; set; } = "";
    public string License { get; set; } = "";
    public ExplorePhoto ToPhoto(Guid placeId, int order, string path) => new()
    {
        Id = Id, PlaceId = placeId, Path = path, AltText = AltEs, AltTextEn = AltEn,
        Attribution = Attribution, SourceUrl = SourceUrl, License = License, SortOrder = order
    };
}

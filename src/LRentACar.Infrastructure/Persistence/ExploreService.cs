using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Text;
using LRentACar.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class ExploreService(
    IDbContextFactory<RentalsDbContext> contextFactory,
    ImageStorageService images) : IExploreService, IAdminExploreService
{
    public async Task<IReadOnlyList<ExplorePlace>> GetPlacesAsync(string? search = null, string? region = null, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var query = db.ExplorePlaces.AsNoTracking()
            .Where(place => place.IsPublished && place.Photos.Count >= ExploreLimits.MinimumPublishedPhotos);
        if (!string.IsNullOrWhiteSpace(region)) query = query.Where(place => place.Region == region.Trim());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(place => place.Title.Contains(term) || place.TitleEn.Contains(term) ||
                place.Region.Contains(term) || place.RegionEn.Contains(term) || place.Summary.Contains(term) || place.SummaryEn.Contains(term) ||
                place.Activities.Contains(term) || place.ActivitiesEn.Contains(term));
        }
        return await query.Include(place => place.Photos.OrderBy(photo => photo.SortOrder).ThenBy(photo => photo.Id))
            .OrderBy(place => place.SortOrder).ThenBy(place => place.Title).ToListAsync(ct);
    }

    public async Task<ExplorePlace?> GetPlaceBySlugAsync(string slug, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.ExplorePlaces.AsNoTracking()
            .Include(place => place.Photos.OrderBy(photo => photo.SortOrder).ThenBy(photo => photo.Id))
            .SingleOrDefaultAsync(place => place.Slug == slug && place.IsPublished && place.Photos.Count >= ExploreLimits.MinimumPublishedPhotos, ct);
    }

    async Task<IReadOnlyList<ExplorePlace>> IAdminExploreService.GetPlacesAsync(CancellationToken ct)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.ExplorePlaces.AsNoTracking()
            .Include(place => place.Photos.OrderBy(photo => photo.SortOrder).ThenBy(photo => photo.Id))
            .OrderBy(place => place.SortOrder).ThenBy(place => place.Title).ToListAsync(ct);
    }

    public async Task<ExplorePlace?> GetPlaceAsync(Guid id, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.ExplorePlaces.AsNoTracking()
            .Include(place => place.Photos.OrderBy(photo => photo.SortOrder).ThenBy(photo => photo.Id))
            .SingleOrDefaultAsync(place => place.Id == id, ct);
    }

    public async Task<Guid> SavePlaceAsync(ExplorePlace place, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(place);
        Normalize(place);
        Validate(place);
        if (place.Id == Guid.Empty || string.IsNullOrEmpty(place.Slug)) throw Error("InvalidPlace");
        ValidateUrl(place.ContentSourceUrl);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        // Publication and photo count changes share serializable transactions so concurrent editors
        // cannot publish an article while another removes its third photograph.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        if (await db.ExplorePlaces.AnyAsync(existing => existing.Id != place.Id && existing.Slug == place.Slug, ct))
            throw Error("DuplicateSlug");
        if (place.IsPublished && await db.ExplorePhotos.CountAsync(photo => photo.PlaceId == place.Id, ct) < ExploreLimits.MinimumPublishedPhotos)
            throw Error("MinimumPhotos");
        var existing = await db.ExplorePlaces.SingleOrDefaultAsync(item => item.Id == place.Id, ct);
        place.UpdatedAtUtc = DateTime.UtcNow;
        if (existing is null)
        {
            // No paths supplied through the article editor are attached without S3 validation.
            place.Photos = [];
            db.ExplorePlaces.Add(place);
        }
        else db.Entry(existing).CurrentValues.SetValues(place);
        await SaveChangesAsync(db, ct);
        await transaction.CommitAsync(ct);
        return place.Id;
    }

    public async Task DeletePlaceAsync(Guid id, CancellationToken ct = default)
    {
        string[] photoPaths;
        await using (var db = await contextFactory.CreateDbContextAsync(ct))
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var place = await db.ExplorePlaces.Include(item => item.Photos).SingleOrDefaultAsync(item => item.Id == id, ct);
            if (place is null) return;
            photoPaths = place.Photos.Select(photo => photo.Path).ToArray();
            db.ExplorePlaces.Remove(place);
            await SaveChangesAsync(db, ct);
            await transaction.CommitAsync(ct);
        }

        // Removing the article and its photo references must not depend on S3 cleanup.
        foreach (var path in photoPaths)
            await images.TryDeleteAsync(path, ct);
    }

    public async Task<Guid> AddPhotoAsync(Guid placeId, ExplorePhoto photo, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(photo);
        Normalize(photo);
        Validate(photo);
        if (photo.Id == Guid.Empty || !await images.ExistsAsync(photo.Path, ct)) throw Error("MissingStoredPhoto");
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var place = await db.ExplorePlaces.SingleOrDefaultAsync(item => item.Id == placeId, ct) ?? throw Error("SaveFirst");
        if (await db.ExplorePhotos.CountAsync(item => item.PlaceId == placeId, ct) >= ExploreLimits.MaximumPhotos)
            throw Error("MaximumPhotos", ExploreLimits.MaximumPhotos);
        if (await db.ExplorePhotos.AnyAsync(item => item.Path == photo.Path || item.Id == photo.Id, ct) ||
            await db.VehiclePhotos.AnyAsync(item => item.Path == photo.Path, ct) ||
            await db.BusinessSettings.AnyAsync(item => item.LogoPath == photo.Path, ct)) throw Error("PhotoAlreadyUsed");
        photo.PlaceId = placeId;
        photo.SortOrder = (await db.ExplorePhotos.Where(item => item.PlaceId == placeId).MaxAsync(item => (int?)item.SortOrder, ct) ?? -1) + 1;
        place.UpdatedAtUtc = DateTime.UtcNow;
        db.ExplorePhotos.Add(photo);
        await SaveChangesAsync(db, ct);
        await transaction.CommitAsync(ct);
        return photo.Id;
    }

    public async Task UpdatePhotoAsync(ExplorePhoto photo, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(photo);
        Normalize(photo);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var existing = await db.ExplorePhotos.SingleOrDefaultAsync(item => item.Id == photo.Id, ct) ?? throw Error("PhotoMissing");
        // Metadata updates cannot move a photo to another article or replace its validated S3 path.
        photo.Path = existing.Path;
        Validate(photo);
        existing.AltText = photo.AltText;
        existing.AltTextEn = photo.AltTextEn;
        existing.Attribution = photo.Attribution;
        existing.SourceUrl = photo.SourceUrl;
        existing.License = photo.License;
        var place = await db.ExplorePlaces.SingleAsync(item => item.Id == existing.PlaceId, ct);
        place.UpdatedAtUtc = DateTime.UtcNow;
        await SaveChangesAsync(db, ct);
    }

    public async Task DeletePhotoAsync(Guid photoId, CancellationToken ct = default)
    {
        string photoPath;
        await using (var db = await contextFactory.CreateDbContextAsync(ct))
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var photo = await db.ExplorePhotos.SingleOrDefaultAsync(item => item.Id == photoId, ct);
            if (photo is null) return;
            var place = await db.ExplorePlaces.SingleAsync(item => item.Id == photo.PlaceId, ct);
            if (place.IsPublished && await db.ExplorePhotos.CountAsync(item => item.PlaceId == place.Id, ct) <= ExploreLimits.MinimumPublishedPhotos)
                throw Error("KeepMinimumPhotos");
            photoPath = photo.Path;
            place.UpdatedAtUtc = DateTime.UtcNow;
            db.ExplorePhotos.Remove(photo);
            await SaveChangesAsync(db, ct);
            await transaction.CommitAsync(ct);
        }

        await images.TryDeleteAsync(photoPath, ct);
    }

    public async Task ReorderPhotosAsync(Guid placeId, IReadOnlyList<Guid> photoIds, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(photoIds);
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var photos = await db.ExplorePhotos.Where(photo => photo.PlaceId == placeId).ToListAsync(ct);
        if (photos.Count != photoIds.Count || photoIds.Distinct().Count() != photoIds.Count || photos.Any(photo => !photoIds.Contains(photo.Id)))
            throw Error("PhotoListChanged");
        for (var index = 0; index < photoIds.Count; index++) photos.Single(photo => photo.Id == photoIds[index]).SortOrder = index;
        var place = await db.ExplorePlaces.SingleOrDefaultAsync(item => item.Id == placeId, ct) ?? throw Error("SaveFirst");
        place.UpdatedAtUtc = DateTime.UtcNow;
        await SaveChangesAsync(db, ct);
        await transaction.CommitAsync(ct);
    }

    private static void Normalize(ExplorePlace place)
    {
        place.Title = Clean(place.Title); place.TitleEn = Clean(place.TitleEn);
        place.Region = Clean(place.Region); place.RegionEn = Clean(place.RegionEn);
        place.Summary = Clean(place.Summary); place.SummaryEn = Clean(place.SummaryEn);
        place.Body = Clean(place.Body); place.BodyEn = Clean(place.BodyEn);
        place.Activities = Clean(place.Activities); place.ActivitiesEn = Clean(place.ActivitiesEn);
        place.ContentSourceUrl = Clean(place.ContentSourceUrl);
        place.Slug = CreateSlug(string.IsNullOrWhiteSpace(place.Slug) ? place.Title : place.Slug);
        ValidateText([place.Title, place.TitleEn, place.Region, place.RegionEn, place.Summary, place.SummaryEn], multiline: false);
        ValidateText([place.Body, place.BodyEn, place.Activities, place.ActivitiesEn], multiline: true);
    }

    private static void Normalize(ExplorePhoto photo)
    {
        photo.Path = Clean(photo.Path); photo.AltText = Clean(photo.AltText); photo.AltTextEn = Clean(photo.AltTextEn);
        photo.Attribution = Clean(photo.Attribution); photo.SourceUrl = Clean(photo.SourceUrl); photo.License = Clean(photo.License);
        ValidateText([photo.AltText, photo.AltTextEn, photo.Attribution, photo.License], multiline: false);
        ValidateUrl(photo.SourceUrl);
    }

    private static void ValidateText(IEnumerable<string> values, bool multiline)
    {
        if (values.Any(value => value.Any(character => char.IsControl(character) && (!multiline || character is not ('\r' or '\n' or '\t')))))
            throw Error("InvalidCharacters");
    }

    private static void Validate(object model)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true))
            throw new CatalogValidationException(string.Join(" ", results.Select(result => result.ErrorMessage)));
    }

    private static void ValidateUrl(string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        if (value.Any(character => char.IsWhiteSpace(character) || char.IsControl(character)) ||
            !Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            !uri.IsDefaultPort || !string.IsNullOrEmpty(uri.UserInfo)) throw Error("InvalidUrl");
    }

    private static string Clean(string? value) => value?.Trim() ?? string.Empty;

    private static string CreateSlug(string value)
    {
        var builder = new StringBuilder();
        foreach (var character in value.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark) continue;
            var lower = char.ToLowerInvariant(character);
            if (lower is >= 'a' and <= 'z' or >= '0' and <= '9') builder.Append(lower);
            else if (builder.Length > 0 && builder[^1] != '-') builder.Append('-');
        }
        return builder.ToString().Trim('-');
    }

    private static CatalogValidationException Error(string key, params object[] arguments) => new(ExploreMessageText.Get(key, arguments));

    private static async Task SaveChangesAsync(RentalsDbContext db, CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 or 547 })
        {
            throw new CatalogValidationException(ExploreMessageText.Get("RecordConflict"), exception);
        }
    }
}

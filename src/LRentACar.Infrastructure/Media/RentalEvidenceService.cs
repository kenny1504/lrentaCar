using System.Data;
using LRentACar.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

public static class RentalEvidenceRegistration
{
    public static IServiceCollection AddRentalEvidence(this IServiceCollection services)
    {
        services.AddSingleton<RentalEvidenceStorage>();
        services.AddScoped<IRentalEvidenceService, RentalEvidenceService>();
        services.AddHostedService<RentalEvidenceCleanupService>();
        return services;
    }
}

internal sealed class RentalEvidenceService(IDbContextFactory<RentalsDbContext> contexts,
    RentalEvidenceStorage storage, ILogger<RentalEvidenceService> logger) : IRentalEvidenceService
{
    public long MaximumFileSizeBytes => RentalEvidenceStorage.MaximumBytes;
    public int MaximumPhotos => RentalEvidenceLimits.MaximumPhotos;

    public async Task<IReadOnlyList<RentalEvidenceInfo>> ListAsync(Guid rentalId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        await using var db = await contexts.CreateDbContextAsync(ct);
        var photos = await db.RentalEvidencePhotos.AsNoTracking().Where(photo => photo.RentalId == rentalId && photo.ExpiresAtUtc > now)
            .OrderBy(photo => photo.UploadedAtUtc).ThenBy(photo => photo.Id)
            .ToListAsync(ct);
        return photos.Select(ToInfo).ToArray();
    }

    public async Task<RentalEvidenceInfo> UploadAsync(Guid rentalId, Stream content, string contentType, long length,
        Guid? uploadId = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        var photoId = uploadId ?? Guid.NewGuid();
        if (photoId == Guid.Empty) throw Error("InvalidUploadId");
        // Retry responses can be lost after the DB commit. A stable per-selection ID returns the same photo.
        var previous = await FindRetryAsync(rentalId, photoId, contentType, length, ct);
        if (previous is not null) return previous;
        await using var image = await RentalEvidenceStorage.ReadValidatedAsync(content, contentType, length, ct);
        RentalEvidencePhoto? written = null;
        try
        {
            await using var db = await contexts.CreateDbContextAsync(ct);
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
            await LockAsync(db, rentalId, ct);
            var rental = await db.RentalServices.AsNoTracking().SingleOrDefaultAsync(value => value.Id == rentalId, ct);
            if (rental is null) throw Error("RentalMissing");
            var expiry = DateTime.SpecifyKind(rental.CreatedAtUtc, DateTimeKind.Utc).AddMonths(2);
            if (expiry <= DateTime.UtcNow) throw Error("Expired");
            if (rental.Status == RentalStatuses.Cancelled) throw Error("Cancelled");
            var existing = await db.RentalEvidencePhotos.AsNoTracking().SingleOrDefaultAsync(photo => photo.Id == photoId, ct);
            if (existing is not null) return ValidateRetry(existing, rentalId, contentType, length);
            if (await db.RentalEvidencePhotos.CountAsync(photo => photo.RentalId == rentalId, ct) >= MaximumPhotos)
                throw Error("MaximumPhotos", MaximumPhotos);
            var photo = new RentalEvidencePhoto
            {
                Id = photoId, RentalId = rentalId, ContentType = contentType, Length = image.Length,
                StorageKey = RentalEvidenceStorage.StorageKey(photoId, contentType),
                UploadedAtUtc = DateTime.UtcNow, ExpiresAtUtc = expiry
            };
            await storage.WriteAsync(photo, image, ct);
            written = photo;
            db.RentalEvidencePhotos.Add(photo);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return ToInfo(photo);
        }
        catch (Exception exception)
        {
            if (written is not null) await RemoveUnlinkedWriteAsync(written);
            if (exception is DbUpdateException)
                throw new CatalogValidationException(RentalEvidenceText.Get("MetadataSaveFailed"), exception);
            throw;
        }
    }

    public async Task<RentalEvidenceFile?> OpenReadAsync(Guid rentalId, Guid photoId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        await using var db = await contexts.CreateDbContextAsync(ct);
        var photo = await db.RentalEvidencePhotos.AsNoTracking().SingleOrDefaultAsync(value => value.Id == photoId
            && value.RentalId == rentalId && value.ExpiresAtUtc > now, ct);
        return photo is null ? null : storage.Open(photo);
    }

    public async Task DeleteAsync(Guid rentalId, Guid photoId, CancellationToken ct = default)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        await LockAsync(db, rentalId, ct);
        var photo = await db.RentalEvidencePhotos.SingleOrDefaultAsync(value => value.Id == photoId && value.RentalId == rentalId, ct);
        if (photo is null) return;
        RentalEvidenceStorage.ValidateMetadata(photo);
        // Keep metadata until disk deletion succeeds, so failures remain eligible for the next cleanup.
        storage.Delete(photo.StorageKey);
        db.RentalEvidencePhotos.Remove(photo);
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException exception)
        {
            throw new CatalogValidationException(RentalEvidenceText.Get("MetadataDeleteFailed"), exception);
        }
    }

    private async Task<RentalEvidenceInfo?> FindRetryAsync(Guid rentalId, Guid photoId, string contentType, long length,
        CancellationToken ct)
    {
        await using var db = await contexts.CreateDbContextAsync(ct);
        var existing = await db.RentalEvidencePhotos.AsNoTracking().SingleOrDefaultAsync(photo => photo.Id == photoId, ct);
        return existing is null ? null : ValidateRetry(existing, rentalId, contentType, length);
    }

    private static RentalEvidenceInfo ValidateRetry(RentalEvidencePhoto photo, Guid rentalId, string contentType, long length)
    {
        if (photo.RentalId != rentalId || photo.ContentType != contentType || photo.Length != length)
            throw Error("InvalidUploadId");
        if (photo.ExpiresAtUtc <= DateTime.UtcNow) throw Error("Expired");
        return ToInfo(photo);
    }

    private async Task RemoveUnlinkedWriteAsync(RentalEvidencePhoto photo)
    {
        try
        {
            // Commit outcome may be unknown after a connection loss; verify before deleting the physical file.
            await using var db = await contexts.CreateDbContextAsync(CancellationToken.None);
            if (!await db.RentalEvidencePhotos.AnyAsync(value => value.StorageKey == photo.StorageKey, CancellationToken.None))
                storage.Delete(photo.StorageKey);
        }
        catch (Exception exception)
        {
            logger.LogWarning("La limpieza diferida revisará una escritura de evidencia sin confirmación. Tipo {ErrorType}.", exception.GetType().Name);
        }
    }

    private static async Task LockAsync(RentalsDbContext db, Guid rentalId, CancellationToken ct)
    {
        var resource = $"LRentACar.RentalEvidence.{rentalId:N}";
        await db.Database.ExecuteSqlInterpolatedAsync($"DECLARE @result int; EXEC @result=sys.sp_getapplock @Resource={resource}, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000; IF @result < 0 THROW 51000, 'Rental evidence lock unavailable.', 1;", ct);
    }

    private static RentalEvidenceInfo ToInfo(RentalEvidencePhoto photo) =>
        new(photo.Id, photo.RentalId, photo.ContentType, photo.Length,
            DateTime.SpecifyKind(photo.UploadedAtUtc, DateTimeKind.Utc), DateTime.SpecifyKind(photo.ExpiresAtUtc, DateTimeKind.Utc));
    private static CatalogValidationException Error(string key, params object[] args) => new(RentalEvidenceText.Get(key, args));
}

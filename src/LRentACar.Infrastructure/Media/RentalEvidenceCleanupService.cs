using LRentACar.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LRentACar.Infrastructure;

internal sealed class RentalEvidenceCleanupService(IServiceScopeFactory scopes,
    IDbContextFactory<RentalsDbContext> contexts, RentalEvidenceStorage storage,
    ILogger<RentalEvidenceCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try { await CleanupAsync(stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
            catch (Exception exception)
            {
                // A cleanup failure never exposes expired photos or stops the host; retry on the next run.
                logger.LogError("No se pudo completar la limpieza temporal de evidencia. Tipo {ErrorType}.", exception.GetType().Name);
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CleanupAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var evidence = scope.ServiceProvider.GetRequiredService<IRentalEvidenceService>();
        var now = DateTime.UtcNow;
        var failures = 0;
        var deleted = 0;
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            await using var db = await contexts.CreateDbContextAsync(ct);
            var batch = await db.RentalEvidencePhotos.AsNoTracking().Where(photo => photo.ExpiresAtUtc <= now)
                .OrderBy(photo => photo.ExpiresAtUtc).ThenBy(photo => photo.Id).Skip(failures).Take(100)
                .Select(photo => new { photo.Id, photo.RentalId }).ToListAsync(ct);
            if (batch.Count == 0) break;
            foreach (var photo in batch)
            {
                try { await evidence.DeleteAsync(photo.RentalId, photo.Id, ct); deleted++; }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
                catch (Exception exception)
                {
                    // Rows whose files could not be deleted stay in SQL for retry, without starving later rows.
                    failures++;
                    logger.LogWarning("Se reintentará eliminar una fotografía de evidencia vencida. Tipo {ErrorType}.", exception.GetType().Name);
                }
            }
        }
        await CleanupOrphansAsync(now.AddDays(-1), ct);
        if (deleted > 0 || failures > 0)
            logger.LogInformation("Limpieza de evidencia: {Deleted} registros eliminados y {Pending} pendientes de reintento.", deleted, failures);
    }

    private async Task CleanupOrphansAsync(DateTime olderThanUtc, CancellationToken ct)
    {
        // Grace period excludes in-flight files; prefix and GUID validation isolate only this storage's objects.
        foreach (var batch in storage.OldOwnedFiles(olderThanUtc).Chunk(100))
        {
            ct.ThrowIfCancellationRequested();
            await using var db = await contexts.CreateDbContextAsync(ct);
            var linked = await db.RentalEvidencePhotos.AsNoTracking().Where(photo => batch.Contains(photo.StorageKey))
                .Select(photo => photo.StorageKey).ToListAsync(ct);
            foreach (var key in batch.Except(linked, StringComparer.Ordinal))
            {
                try { storage.Delete(key); }
                catch (CatalogValidationException) { /* The storage logs the error; leave for the next run. */ }
            }
        }
    }
}

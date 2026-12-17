namespace LRentACar.Core;

public interface IExploreService
{
    Task<IReadOnlyList<ExplorePlace>> GetPlacesAsync(string? search = null, string? region = null, CancellationToken ct = default);
    Task<ExplorePlace?> GetPlaceBySlugAsync(string slug, CancellationToken ct = default);
}

public interface IAdminExploreService
{
    Task<IReadOnlyList<ExplorePlace>> GetPlacesAsync(CancellationToken ct = default);
    Task<ExplorePlace?> GetPlaceAsync(Guid id, CancellationToken ct = default);
    Task<Guid> SavePlaceAsync(ExplorePlace place, CancellationToken ct = default);
    Task DeletePlaceAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddPhotoAsync(Guid placeId, ExplorePhoto photo, CancellationToken ct = default);
    Task UpdatePhotoAsync(ExplorePhoto photo, CancellationToken ct = default);
    Task DeletePhotoAsync(Guid photoId, CancellationToken ct = default);
    Task ReorderPhotosAsync(Guid placeId, IReadOnlyList<Guid> photoIds, CancellationToken ct = default);
}

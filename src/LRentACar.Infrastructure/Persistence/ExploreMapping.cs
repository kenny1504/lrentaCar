using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

internal static class ExploreMapping
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExplorePlace>(entity =>
        {
            entity.HasIndex(place => place.Slug).IsUnique();
            entity.HasIndex(place => new { place.IsPublished, place.SortOrder });
            entity.HasMany(place => place.Photos).WithOne().HasForeignKey(photo => photo.PlaceId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ExplorePhoto>().HasIndex(photo => new { photo.PlaceId, photo.SortOrder });
        // Kept independently so deleting a seeded article never recreates it on another import.
        modelBuilder.Entity<ExploreSeedImport>().HasKey(import => import.PlaceId);
    }
}

public sealed class ExploreSeedImport
{
    public Guid PlaceId { get; set; }
    public bool Completed { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

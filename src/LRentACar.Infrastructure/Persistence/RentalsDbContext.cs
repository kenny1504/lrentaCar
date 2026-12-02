using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class RentalsDbContext(DbContextOptions<RentalsDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehiclePhoto> VehiclePhotos => Set<VehiclePhoto>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BusinessSettings> BusinessSettings => Set<BusinessSettings>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<CatalogSeedImport> CatalogSeedImports => Set<CatalogSeedImport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(v => v.Slug).IsUnique();
            entity.HasIndex(v => new { v.IsPublished, v.CategoryId });
            entity.HasOne<Category>().WithMany().HasForeignKey(v => v.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(v => v.Photos).WithOne().HasForeignKey(p => p.VehicleId).OnDelete(DeleteBehavior.Cascade);
            // SQL Server stores explicit currency amounts as exact decimal values.
            foreach (var property in new[] { nameof(Vehicle.DailyUsd), nameof(Vehicle.DailyNio), nameof(Vehicle.HourlyUsd), nameof(Vehicle.HourlyNio) })
                entity.Property<decimal?>(property).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Category>().HasIndex(c => c.Slug).IsUnique();
        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.Property(a => a.Email).HasMaxLength(254);
            entity.Property(a => a.PasswordHash).HasMaxLength(1024);
            entity.HasIndex(a => a.Email).IsUnique();
        });
        modelBuilder.Entity<VehiclePhoto>().Property(p => p.Path).HasMaxLength(2048);
        modelBuilder.Entity<BusinessSettings>().Property(b => b.Id).ValueGeneratedNever();
        modelBuilder.Entity<CatalogSeedImport>().HasKey(import => import.VehicleId);
    }
}

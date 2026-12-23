using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

public sealed class RentalsDbContext(DbContextOptions<RentalsDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehiclePhoto> VehiclePhotos => Set<VehiclePhoto>();
    public DbSet<VehicleUnit> VehicleUnits => Set<VehicleUnit>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<BusinessSettings> BusinessSettings => Set<BusinessSettings>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<CatalogSeedImport> CatalogSeedImports => Set<CatalogSeedImport>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerDocument> CustomerDocuments => Set<CustomerDocument>();
    public DbSet<RentalServiceRecord> RentalServices => Set<RentalServiceRecord>();
    public DbSet<RentalEvidencePhoto> RentalEvidencePhotos => Set<RentalEvidencePhoto>();
    public DbSet<ExplorePlace> ExplorePlaces => Set<ExplorePlace>();
    public DbSet<ExplorePhoto> ExplorePhotos => Set<ExplorePhoto>();
    public DbSet<ExploreSeedImport> ExploreSeedImports => Set<ExploreSeedImport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(v => v.Slug).IsUnique();
            entity.HasIndex(v => new { v.IsPublished, v.CategoryId });
            entity.HasOne<Category>().WithMany().HasForeignKey(v => v.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(v => v.Photos).WithOne().HasForeignKey(p => p.VehicleId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(v => v.Units).WithOne().HasForeignKey(unit => unit.VehicleId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(v => v.Quantity).HasDefaultValue(1);
            entity.ToTable(table => table.HasCheckConstraint("CK_Vehicles_Quantity", "[Quantity] >= 1"));
            // SQL Server stores explicit currency amounts as exact decimal values.
            foreach (var property in new[] { nameof(Vehicle.DailyUsd), nameof(Vehicle.DailyNio), nameof(Vehicle.HourlyUsd), nameof(Vehicle.HourlyNio) })
                entity.Property<decimal?>(property).HasPrecision(18, 2);
            // Nullable storage preserves legacy rows until their policies are configured.
            entity.Property(v => v.MinimumRentalDays).IsRequired(false);
            entity.Property(v => v.DepositUsd).HasPrecision(18, 2).IsRequired(false);
        });

        modelBuilder.Entity<VehicleUnit>(entity =>
        {
            entity.Property(unit => unit.Plate).HasMaxLength(VehiclePlatePolicy.MaxPlateLength).IsRequired();
            entity.Property(unit => unit.NormalizedPlate).HasMaxLength(VehiclePlatePolicy.MaxPlateLength).IsRequired();
            entity.HasIndex(unit => unit.NormalizedPlate).IsUnique();
            entity.HasIndex(unit => new { unit.VehicleId, unit.IsActive });
            entity.ToTable(table => table.HasCheckConstraint("CK_VehicleUnits_Plate", "LEN(LTRIM(RTRIM([Plate]))) > 0 AND LEN([NormalizedPlate]) > 0"));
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
        ReservationMapping.Configure(modelBuilder.Entity<Reservation>());
        CustomerMapping.Configure(modelBuilder);
        modelBuilder.Entity<RentalEvidencePhoto>(entity =>
        {
            entity.HasOne<RentalServiceRecord>().WithMany().HasForeignKey(photo => photo.RentalId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(photo => photo.StorageKey).HasMaxLength(64).IsRequired();
            entity.Property(photo => photo.ContentType).HasMaxLength(32).IsRequired();
            entity.HasIndex(photo => photo.StorageKey).IsUnique();
            entity.HasIndex(photo => new { photo.RentalId, photo.UploadedAtUtc });
            entity.HasIndex(photo => photo.ExpiresAtUtc);
            entity.ToTable(table => table.HasCheckConstraint("CK_RentalEvidencePhotos_Length",
                FormattableString.Invariant($"[Length] > 0 AND [Length] <= {RentalEvidenceLimits.MaximumFileSizeBytes}")));
        });
        ExploreMapping.Configure(modelBuilder);
    }
}

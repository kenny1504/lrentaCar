using LRentACar.Core;
using Microsoft.EntityFrameworkCore;

namespace LRentACar.Infrastructure;

internal static class CustomerMapping
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.FirstName).HasMaxLength(100);
            entity.Property(c => c.LastName).HasMaxLength(100);
            entity.Property(c => c.Email).HasMaxLength(254);
            entity.Property(c => c.MobilePhone).HasMaxLength(40);
            entity.Property(c => c.Address).HasMaxLength(500);
            entity.Property(c => c.City).HasMaxLength(120);
            entity.Property(c => c.IdentityDocumentType).HasMaxLength(20);
            entity.Property(c => c.IdentityDocumentNumber).HasMaxLength(80);
            entity.Property(c => c.NormalizedIdentityDocument).HasMaxLength(110);
            entity.HasIndex(c => c.NormalizedIdentityDocument).IsUnique().HasFilter("[NormalizedIdentityDocument] IS NOT NULL");
            entity.Property(c => c.LicenseNumber).HasMaxLength(80);
            entity.Property(c => c.LicenseCountry).HasMaxLength(120);
            entity.Property(c => c.EmergencyContactName).HasMaxLength(200);
            entity.Property(c => c.EmergencyContactPhone).HasMaxLength(40);
            entity.Property(c => c.Notes).HasMaxLength(2000);
            entity.Property(c => c.RowVersion).IsRowVersion();
        });
        modelBuilder.Entity<CustomerDocument>(entity =>
        {
            entity.HasOne<Customer>().WithMany().HasForeignKey(d => d.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(d => d.Kind).HasConversion<string>().HasMaxLength(30);
            entity.Property(d => d.StorageKey).HasMaxLength(1024);
            entity.Property(d => d.ContentType).HasMaxLength(100);
            entity.HasIndex(d => new { d.CustomerId, d.Kind, d.UploadedAtUtc });
        });
        modelBuilder.Entity<RentalServiceRecord>(entity =>
        {
            entity.HasIndex(r => r.SubmissionId).IsUnique();
            entity.Property(r => r.SubmissionFingerprint).HasMaxLength(64);
            entity.Property(r => r.Number).HasMaxLength(40);
            entity.HasIndex(r => r.Number).IsUnique();
            entity.Property(r => r.Status).HasMaxLength(20);
            entity.HasIndex(r => r.ReservationId).IsUnique().HasFilter("[ReservationId] IS NOT NULL");
            entity.HasOne<Reservation>().WithMany().HasForeignKey(r => r.ReservationId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Customer>().WithMany().HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(r => new { r.VehicleId, r.Status, r.PickupAt, r.ReturnAt });
            entity.HasIndex(r => new { r.VehicleUnitId, r.Status, r.PickupAt, r.ReturnAt });
            entity.HasOne<VehicleUnit>().WithMany().HasForeignKey(r => r.VehicleUnitId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(r => r.VehiclePlate).HasMaxLength(VehiclePlatePolicy.MaxPlateLength);
            entity.Property(r => r.VehicleName).HasMaxLength(140);
            entity.Property(r => r.CustomerName).HasMaxLength(201);
            entity.Property(r => r.Currency).HasMaxLength(3);
            entity.Property(r => r.Total).HasPrecision(18, 2);
            entity.Property(r => r.AdditionalChargesTotal).HasPrecision(18, 2).HasDefaultValue(0m);
            entity.Property(r => r.AdditionalChargesJson).HasDefaultValue("[]");
            entity.Property(r => r.DiscountsTotal).HasPrecision(18, 2).HasDefaultValue(0m);
            entity.Property(r => r.DiscountsJson).HasDefaultValue("[]");
            entity.Property(r => r.Notes).HasMaxLength(2000);
            entity.Property(r => r.RowVersion).IsRowVersion();
            entity.ToTable("RentalServices", table =>
            {
                table.HasCheckConstraint("CK_RentalServices_Dates", "[ReturnAt] > [PickupAt]");
                table.HasCheckConstraint("CK_RentalServices_Amount", "[Total] >= 0");
                table.HasCheckConstraint("CK_RentalServices_AdditionalChargesTotal", "[AdditionalChargesTotal] >= 0 AND [AdditionalChargesTotal] < [Total] + [DiscountsTotal]");
                table.HasCheckConstraint("CK_RentalServices_AdditionalChargesJson", "ISJSON([AdditionalChargesJson]) = 1 AND LEFT(LTRIM([AdditionalChargesJson]), 1) = '['");
                table.HasCheckConstraint("CK_RentalServices_DiscountsTotal", "[DiscountsTotal] >= 0");
                table.HasCheckConstraint("CK_RentalServices_DiscountsJson", "ISJSON([DiscountsJson]) = 1 AND LEFT(LTRIM([DiscountsJson]), 1) = '['");
                table.HasCheckConstraint("CK_RentalServices_Status", "[Status] IN ('Confirmed', 'Completed', 'Cancelled')");
                table.HasCheckConstraint("CK_RentalServices_HandoverOdometerKm", "[HandoverOdometerKm] IS NULL OR [HandoverOdometerKm] >= 0");
                table.HasCheckConstraint("CK_RentalServices_HandoverFuelPercent", "[HandoverFuelPercent] IS NULL OR [HandoverFuelPercent] BETWEEN 0 AND 100");
            });
        });
    }
}

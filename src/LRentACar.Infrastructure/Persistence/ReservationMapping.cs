using LRentACar.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LRentACar.Infrastructure;

internal static class ReservationMapping
{
    public static void Configure(EntityTypeBuilder<Reservation> entity)
    {
        entity.HasIndex(r => r.SubmissionId).IsUnique();
        entity.HasIndex(r => new { r.VehicleId, r.PickupAt, r.ReturnAt });
        entity.Property(r => r.SubmissionFingerprint).HasMaxLength(64);
        entity.Property(r => r.Status).HasMaxLength(20);
        entity.Property(r => r.VehicleName).HasMaxLength(140);
        entity.Property(r => r.VehicleSlug).HasMaxLength(160);
        entity.Property(r => r.VehiclePhotoPath).HasMaxLength(2048);
        entity.Property(r => r.PickupPlaceCode).HasMaxLength(40).HasDefaultValue(ReservationPlaces.LocalCode);
        entity.Property(r => r.ReturnPlaceCode).HasMaxLength(40).HasDefaultValue(ReservationPlaces.LocalCode);
        entity.Property(r => r.PickupLocationName).HasMaxLength(120);
        entity.Property(r => r.ReturnLocationName).HasMaxLength(120);
        entity.Property(r => r.PickupLocationAddress).HasMaxLength(500);
        entity.Property(r => r.ReturnLocationAddress).HasMaxLength(500);
        entity.Property(r => r.TimeZoneId).HasMaxLength(80);
        entity.Property(r => r.Currency).HasMaxLength(3);
        entity.Property(r => r.Period).HasMaxLength(4);
        entity.Property(r => r.UnitPrice).HasPrecision(18, 2);
        entity.Property(r => r.Total).HasPrecision(18, 2);
        entity.Property(r => r.DepositUsd).HasPrecision(18, 2);
        entity.Property(r => r.CustomerFirstName).HasMaxLength(100);
        entity.Property(r => r.CustomerLastName).HasMaxLength(100);
        entity.Property(r => r.CustomerEmail).HasMaxLength(254);
        entity.Property(r => r.CustomerMobilePhone).HasMaxLength(40);
        entity.Property(r => r.CustomerAddress).HasMaxLength(500);
        entity.Property(r => r.CustomerCity).HasMaxLength(120);
        entity.Property(r => r.Notes).HasMaxLength(2000);
        entity.Property(r => r.WhatsAppNumber).HasMaxLength(15);
        entity.ToTable("Reservations", table =>
        {
            table.HasCheckConstraint("CK_Reservations_Dates", "[ReturnAt] > [PickupAt]");
            table.HasCheckConstraint("CK_Reservations_Amounts", "[RentalUnits] > 0 AND [UnitPrice] > 0 AND [Total] > 0");
        });
    }
}

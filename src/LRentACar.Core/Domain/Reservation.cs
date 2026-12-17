namespace LRentACar.Core;

// Snapshots preserve the reservation when catalogue entries are edited or removed.
// Registered means saved for the business to review; it does not allocate a vehicle.
public sealed class Reservation
{
    public long Id { get; set; }
    public Guid SubmissionId { get; set; }
    public string SubmissionFingerprint { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string Status { get; set; } = ReservationStatuses.Registered;
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public Guid VehicleId { get; set; }
    public string VehicleName { get; set; } = string.Empty;
    public string VehicleSlug { get; set; } = string.Empty;
    public string? VehiclePhotoPath { get; set; }
    public string PickupPlaceCode { get; set; } = ReservationPlaces.LocalCode;
    public Guid? PickupLocationId { get; set; }
    public string PickupLocationName { get; set; } = string.Empty;
    public string PickupLocationAddress { get; set; } = string.Empty;
    public string ReturnPlaceCode { get; set; } = ReservationPlaces.LocalCode;
    public Guid? ReturnLocationId { get; set; }
    public string ReturnLocationName { get; set; } = string.Empty;
    public string ReturnLocationAddress { get; set; } = string.Empty;
    public DateTime PickupAt { get; set; }
    public DateTime ReturnAt { get; set; }
    public string TimeZoneId { get; set; } = "America/Managua";
    public string Currency { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public int RentalUnits { get; set; }
    public int? MinimumRentalDays { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
    public decimal? DepositUsd { get; set; }
    public bool? InsuranceIncluded { get; set; }
    public string CustomerFirstName { get; set; } = string.Empty;
    public string CustomerLastName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerMobilePhone { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public string CustomerCity { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string WhatsAppNumber { get; set; } = string.Empty;
}

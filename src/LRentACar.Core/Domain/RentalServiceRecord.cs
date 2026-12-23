namespace LRentACar.Core;

// A confirmed rental is distinct from a public request. Snapshots never follow later catalogue edits.
public sealed class RentalServiceRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SubmissionId { get; set; }
    public string SubmissionFingerprint { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public string Status { get; set; } = RentalStatuses.Confirmed;
    public long? ReservationId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid VehicleId { get; set; }
    // Legacy rentals remain unassigned; new confirmations identify a physical unit.
    public Guid? VehicleUnitId { get; set; }
    public string? VehiclePlate { get; set; }
    public string VehicleName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime PickupAt { get; set; }
    public DateTime ReturnAt { get; set; }
    public string Currency { get; set; } = string.Empty;
    // Service amount including additional charges and discounts, before the separately identified USD deposit.
    public decimal Total { get; set; }
    public decimal AdditionalChargesTotal { get; set; }
    public string AdditionalChargesJson { get; set; } = "[]";
    public decimal DiscountsTotal { get; set; }
    public string DiscountsJson { get; set; } = "[]";
    public string QuoteSnapshotJson { get; set; } = string.Empty;
    public string CustomerSnapshotJson { get; set; } = string.Empty;
    public string DocumentsSnapshotJson { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int? HandoverOdometerKm { get; set; }
    public int? HandoverFuelPercent { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

public static class ReservationStatuses
{
    public const string Registered = "Registered";
    public const string Reviewed = "Reviewed";
    public const string Contracted = "Contracted";
    public const string Cancelled = "Cancelled";
    public static bool IsValid(string? value) => value is Registered or Reviewed or Contracted or Cancelled;
}

public static class RentalStatuses
{
    public const string Confirmed = "Confirmed";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public static bool IsValid(string? value) => value is Confirmed or Completed or Cancelled;
}

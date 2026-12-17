using System.ComponentModel.DataAnnotations;

namespace LRentACar.Core;

// One physical vehicle within a catalogue entry. Retired units retain rental references.
public sealed class VehicleUnit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VehicleId { get; set; }

    [StringLength(VehiclePlatePolicy.MaxPlateLength)]
    public string Plate { get; set; } = string.Empty;

    public string NormalizedPlate { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

using System.ComponentModel.DataAnnotations;

namespace LRentACar.Core;

public sealed class Vehicle : IValidatableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Escribe el nombre del vehículo."), StringLength(140)]
    public string Name { get; set; } = string.Empty;

    [StringLength(160)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe la marca."), StringLength(80)]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe el modelo."), StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Range(1950, 2100, ErrorMessage = "Escribe un año entre 1950 y 2100.")]
    public int? Year { get; set; }

    [Range(0, 9_999_999, ErrorMessage = "El kilometraje debe ser cero o mayor.")]
    public int? MileageKm { get; set; }

    public Guid CategoryId { get; set; }

    [StringLength(60)]
    public string Transmission { get; set; } = string.Empty;

    [StringLength(60)]
    public string Drivetrain { get; set; } = string.Empty;

    [StringLength(60)]
    public string Fuel { get; set; } = string.Empty;

    [Range(1, 100, ErrorMessage = "La capacidad debe estar entre 1 y 100 pasajeros.")]
    public int? Seats { get; set; }

    [Range(0, 100, ErrorMessage = "El equipaje debe estar entre 0 y 100 piezas.")]
    public int? Luggage { get; set; }

    public bool? AirConditioning { get; set; }

    [StringLength(6000)]
    public string Description { get; set; } = string.Empty;

    public bool IsPublished { get; set; }

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(RentalManagementText), ErrorMessageResourceName = nameof(RentalManagementText.QuantityInvalid))]
    public int Quantity { get; set; } = 1;

    // Legacy storage only. Active rental policy belongs to BusinessSettings.
    public int? MinimumRentalDays { get; set; } = 2;

    [Required(ErrorMessageResourceType = typeof(RentalPolicyText), ErrorMessageResourceName = nameof(RentalPolicyText.DepositRequired))]
    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessageResourceType = typeof(RentalPolicyText), ErrorMessageResourceName = nameof(RentalPolicyText.DepositRange))]
    public decimal? DepositUsd { get; set; }

    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "La tarifa debe ser mayor a cero.")]
    public decimal? DailyUsd { get; set; }

    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "La tarifa debe ser mayor a cero.")]
    public decimal? DailyNio { get; set; }

    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "La tarifa debe ser mayor a cero.")]
    public decimal? HourlyUsd { get; set; }

    [Range(typeof(decimal), "0.01", "999999999.99", ErrorMessage = "La tarifa debe ser mayor a cero.")]
    public decimal? HourlyNio { get; set; }

    [Range(0, 100000)]
    public int SortOrder { get; set; }

    public List<VehiclePhoto> Photos { get; set; } = [];
    public List<VehicleUnit> Units { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CategoryId == Guid.Empty)
            yield return new ValidationResult("Selecciona una categoría.", [nameof(CategoryId)]);

        if (DepositUsd is { } deposit && decimal.Round(deposit, 2) != deposit)
            yield return new ValidationResult(RentalPolicyText.DepositDecimals, [nameof(DepositUsd)]);

        foreach (var error in VehiclePlatePolicy.ValidateUnits(this))
            yield return error;

        foreach (var (name, value) in new[]
                 {
                     (nameof(DailyUsd), DailyUsd), (nameof(DailyNio), DailyNio),
                     (nameof(HourlyUsd), HourlyUsd), (nameof(HourlyNio), HourlyNio)
                 })
        {
            if (value.HasValue && decimal.Round(value.Value, 2) != value.Value)
                yield return new ValidationResult("Utiliza como máximo dos decimales en la tarifa.", [name]);
        }
    }
}

public sealed class VehiclePhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VehicleId { get; set; }
    public string Path { get; set; } = string.Empty;

    [StringLength(200)]
    public string AltText { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}

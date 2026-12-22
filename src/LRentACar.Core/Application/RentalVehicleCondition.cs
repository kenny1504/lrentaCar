namespace LRentACar.Core;

public static class RentalVehicleCondition
{
    // A missing reading is distinct from an empty tank or a zero-kilometre odometer.
    public static void Validate(int? odometerKm, int? fuelPercent)
    {
        if (odometerKm is < 0)
            throw new CatalogValidationException(RentalManagementText.Get("OdometerInvalid"));
        if (fuelPercent is < 0 or > 100)
            throw new CatalogValidationException(RentalManagementText.Get("FuelLevelInvalid"));
    }
}

namespace LRentACar.Core;

public enum ReservationPlaceKind { Local, Department, AutonomousRegion, Airport }

public sealed record ReservationPlace(string Code, string Name, ReservationPlaceKind Kind);

public static class ReservationPlaces
{
    public const string LocalCode = "local";
    public const string AirportCode = "airport";

    // Administrative areas are delivery preferences, not business branches or promised coverage.
    public static IReadOnlyList<ReservationPlace> All { get; } = Array.AsReadOnly<ReservationPlace>(
    [
        new(LocalCode, "En local", ReservationPlaceKind.Local),
        new(AirportCode, "Aeropuerto", ReservationPlaceKind.Airport),
        new("boaco", "Boaco", ReservationPlaceKind.Department),
        new("carazo", "Carazo", ReservationPlaceKind.Department),
        new("chinandega", "Chinandega", ReservationPlaceKind.Department),
        new("chontales", "Chontales", ReservationPlaceKind.Department),
        new("esteli", "Estelí", ReservationPlaceKind.Department),
        new("granada", "Granada", ReservationPlaceKind.Department),
        new("jinotega", "Jinotega", ReservationPlaceKind.Department),
        new("leon", "León", ReservationPlaceKind.Department),
        new("madriz", "Madriz", ReservationPlaceKind.Department),
        new("managua", "Managua", ReservationPlaceKind.Department),
        new("masaya", "Masaya", ReservationPlaceKind.Department),
        new("matagalpa", "Matagalpa", ReservationPlaceKind.Department),
        new("nueva-segovia", "Nueva Segovia", ReservationPlaceKind.Department),
        new("rio-san-juan", "Río San Juan", ReservationPlaceKind.Department),
        new("rivas", "Rivas", ReservationPlaceKind.Department),
        new("costa-caribe-norte", "Región Autónoma de la Costa Caribe Norte", ReservationPlaceKind.AutonomousRegion),
        new("costa-caribe-sur", "Región Autónoma de la Costa Caribe Sur", ReservationPlaceKind.AutonomousRegion)
    ]);

    public static ReservationPlace? Find(string? code) => All.FirstOrDefault(place =>
        string.Equals(place.Code, code?.Trim(), StringComparison.OrdinalIgnoreCase));
}

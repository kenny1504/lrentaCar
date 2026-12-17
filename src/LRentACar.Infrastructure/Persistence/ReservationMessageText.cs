using System.Globalization;
using System.Resources;

namespace LRentACar.Infrastructure;

internal static class ReservationMessageText
{
    private static readonly ResourceManager Resources = new(
        "LRentACar.Infrastructure.Resources.ReservationMessages", typeof(ReservationMessageText).Assembly);

    public static string Get(string key, params object[] arguments)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture)
            ?? throw new MissingManifestResourceException($"Missing reservation message resource: {key}");
        return arguments.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, arguments);
    }

    public static string PlaceName(string name) => name switch
    {
        "En local" => Get("PlaceLocal"),
        "Aeropuerto" => Get("PlaceAirport"),
        "Región Autónoma de la Costa Caribe Norte" => Get("PlaceNorthCaribbean"),
        "Región Autónoma de la Costa Caribe Sur" => Get("PlaceSouthCaribbean"),
        _ => name
    };
}

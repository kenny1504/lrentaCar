using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public static class ReservationCustomerText
{
    private static readonly ResourceManager Resources = new("LRentACar.Core.Resources.ReservationCustomer", typeof(ReservationCustomerText).Assembly);
    private static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture)
        ?? throw new MissingManifestResourceException($"Missing reservation customer resource: {key}");

    public static string WhatsAppRequired => Get(nameof(WhatsAppRequired));
    public static string WhatsAppInvalid => Get(nameof(WhatsAppInvalid));
    public static string EmailInvalid => Get(nameof(EmailInvalid));
}

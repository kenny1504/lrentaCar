using LRentACar.Core;

namespace LRentACar.Web.Presentation;

/// <summary>Available public prices for the range UI; filtering remains in the catalog service.</summary>
public sealed record CatalogPriceRange(string Currency, string Period, decimal Minimum, decimal Maximum)
{
    public static IReadOnlyList<CatalogPriceRange> FromVehicles(IReadOnlyList<Vehicle> vehicles, BusinessSettings settings)
    {
        var ranges = new List<CatalogPriceRange>();
        foreach (var currency in new[] { "USD", "NIO" }.Where(c => c == "USD" ? settings.UsdEnabled : settings.NioEnabled))
        foreach (var period in new[] { "day", "hour" }.Where(p => p == "day" ? settings.DailyRentalEnabled : settings.HourlyRentalEnabled))
        {
            var prices = vehicles.Select(v => VehiclePricing.GetPrice(v, currency, period)).OfType<decimal>().ToArray();
            if (prices.Length > 0) ranges.Add(new(currency, period, prices.Min(), prices.Max()));
        }
        return ranges;
    }
}

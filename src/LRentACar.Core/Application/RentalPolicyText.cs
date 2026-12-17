using System.Globalization;
using System.Resources;

namespace LRentACar.Core;

public static class RentalPolicyText
{
    private static readonly ResourceManager Resources = new("LRentACar.Core.Resources.RentalPolicy", typeof(RentalPolicyText).Assembly);
    private static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture)
        ?? throw new MissingManifestResourceException($"Missing rental policy resource: {key}");

    public static string MinimumRequired => Get(nameof(MinimumRequired));
    public static string MinimumRange => Get(nameof(MinimumRange));
    public static string YearsInBusinessRange => Get(nameof(YearsInBusinessRange));
    public static string ReferenceYearRange => Get(nameof(ReferenceYearRange));
    public static string DepositRequired => Get(nameof(DepositRequired));
    public static string DepositRange => Get(nameof(DepositRange));
    public static string DepositDecimals => Get(nameof(DepositDecimals));
    public static string SeedDepositState => Get(nameof(SeedDepositState));
}

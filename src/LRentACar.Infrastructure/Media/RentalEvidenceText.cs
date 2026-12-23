using System.Globalization;
using System.Resources;

namespace LRentACar.Infrastructure;

internal static class RentalEvidenceText
{
    private static readonly ResourceManager Resources = new("LRentACar.Infrastructure.Resources.RentalEvidence", typeof(RentalEvidenceText).Assembly);
    public static string Get(string key, params object[] args)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture)
            ?? throw new MissingManifestResourceException($"Missing rental evidence resource: {key}");
        return args.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, args);
    }
}

using System.Globalization;
using System.Resources;

namespace LRentACar.Infrastructure;

internal static class ExploreMessageText
{
    private static readonly ResourceManager Resources = new("LRentACar.Infrastructure.Resources.ExploreMessages", typeof(ExploreMessageText).Assembly);

    public static string Get(string key, params object[] arguments)
    {
        var text = Resources.GetString(key, CultureInfo.CurrentUICulture)
            ?? throw new MissingManifestResourceException($"Missing explore message resource: {key}");
        return arguments.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, arguments);
    }
}

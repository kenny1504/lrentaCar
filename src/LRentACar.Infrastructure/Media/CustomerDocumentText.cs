using System.Globalization;
using System.Resources;

namespace LRentACar.Infrastructure;

internal static class CustomerDocumentText
{
    private static readonly ResourceManager Resources = new("LRentACar.Infrastructure.Resources.CustomerDocuments", typeof(CustomerDocumentText).Assembly);

    public static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture)
        ?? throw new MissingManifestResourceException($"Missing customer document resource: {key}");
}

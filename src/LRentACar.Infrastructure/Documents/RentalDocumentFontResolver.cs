using PdfSharp.Fonts;

namespace LRentACar.Infrastructure;

// Ship the same licensed brand fonts already used by the website; no Windows/Linux font dependency.
internal sealed class RentalDocumentFontResolver(string webRoot) : IFontResolver
{
    private static readonly object ConfigurationLock = new();
    private static bool _configured;
    private readonly Dictionary<string, byte[]> _fonts = new(StringComparer.Ordinal)
    {
        ["Barlow-Regular"] = File.ReadAllBytes(Path.Combine(webRoot, "fonts", "Barlow-Regular.ttf")),
        ["Barlow-Bold"] = File.ReadAllBytes(Path.Combine(webRoot, "fonts", "Barlow-Bold.ttf")),
        ["BarlowCondensed-Bold"] = File.ReadAllBytes(Path.Combine(webRoot, "fonts", "BarlowCondensed-Bold.ttf"))
    };

    public static void EnsureConfigured(string webRoot)
    {
        lock (ConfigurationLock)
        {
            if (_configured) return;
            GlobalFontSettings.FontResolver ??= new RentalDocumentFontResolver(webRoot);
            // MigraDoc creates its error-display font eagerly, even when all document images are valid.
            MigraDoc.PredefinedFontsAndChars.ErrorFontName = "Barlow";
            _configured = true;
        }
    }

    public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic) => familyName.ToLowerInvariant() switch
    {
        "barlow" => new FontResolverInfo(bold ? "Barlow-Bold" : "Barlow-Regular", false, italic),
        "barlow condensed" => new FontResolverInfo("BarlowCondensed-Bold", false, italic),
        _ => null
    };

    public byte[]? GetFont(string faceName) => _fonts.GetValueOrDefault(faceName);
}

using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class CatalogPhotos
{
    public static VehiclePhoto? Cover(Vehicle vehicle) => vehicle.Photos.OrderBy(p => p.SortOrder).FirstOrDefault();

    // Only these exact source posters were checked with the complete car visible.
    // Replacement uploads keep their full frame, as does the detail gallery.
    public static bool CanCrop(Vehicle vehicle) => Cover(vehicle) is { } photo
        && VerifiedCrops.TryGetValue(vehicle.Slug, out var filename)
        && Uri.TryCreate(photo.Path, UriKind.Absolute, out var uri)
        && uri.Host == "biossoft-mereb-crm.s3.amazonaws.com"
        && uri.AbsolutePath.EndsWith("/" + filename, StringComparison.OrdinalIgnoreCase);

    private static readonly IReadOnlyDictionary<string, string> VerifiedCrops = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["suzuki-alto"] = "021e94fb4b6344d1a51a7fb7e287d68e.png",
        ["suzuki-swift"] = "12eea22e352e40bb81a30b9edd8ee3ec.png",
        ["suzuki-baleno"] = "e15af27e517849f187445db76ad812e7.png",
        ["chevrolet-spark"] = "915a891a1df542278d1d6a4fc54d44cc.png",
        ["chevrolet-tracker"] = "4c7d3a1205a4475388e29c5f3342e29b.png",
        ["toyota-hilux"] = "d9d70d70cb424acdbaeae3488b5278c7.png",
        ["toyota-corolla"] = "f9e8b1df33e34a93a1c684a9235cb7f3.png",
        ["hyundai-elantra"] = "b90ed529dc7047728bbbfc13d0094c26.png",
        ["chevrolet-n400"] = "09c1b57944254f65bb2d5a98d7f54ec1.png"
    };
}

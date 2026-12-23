using Microsoft.AspNetCore.Components.Web;

namespace LRentACar.Web.Presentation;

public static class InteractiveRenderModes
{
    // Editable islands must start with the live circuit, not a disposable HTML form.
    public static InteractiveServerRenderMode ServerWithoutPrerender { get; } = new(prerender: false);
}

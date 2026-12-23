import { showNavigationLoading } from "../LRentACar.Web.lib.module.js";

// Browser navigation interop only. C# owns dirty state, confirmation and navigation.
export function create(anchor, component) {
    const scope = anchor instanceof Element && anchor.isConnected ? anchor.closest(".admin-shell") : null;
    const events = new AbortController();
    let blocked = false, disposed = false;

    scope?.addEventListener("click", event => {
        if (disposed || !anchor.isConnected || event.defaultPrevented || event.button !== 0 ||
            event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;

        const link = event.target instanceof Element ? event.target.closest("a[href]") : null;
        if (!link || !scope.contains(link) || link.hasAttribute("download") ||
            (link.target && link.target.toLowerCase() !== "_self")) return;

        const destination = new URL(link.href, document.baseURI);
        if (destination.protocol !== "http:" && destination.protocol !== "https:") return;
        if (destination.origin === location.origin && destination.pathname === location.pathname &&
            destination.search === location.search && destination.hash) return;

        event.preventDefault();
        event.stopImmediatePropagation();
        if (blocked) return;
        blocked = true;
        component.invokeMethodAsync("RequestBrowserNavigation", destination.href).catch(error => {
            if (disposed || !anchor.isConnected) return;
            blocked = false;
            console.error("No se pudo comprobar la salida del formulario.", error);
        });
    }, { capture: true, signal: events.signal });

    return {
        showNavigationLoading,
        sync(nextBlocked) { if (!disposed) blocked = nextBlocked; },
        dispose() { disposed = true; blocked = false; events.abort(); }
    };
}

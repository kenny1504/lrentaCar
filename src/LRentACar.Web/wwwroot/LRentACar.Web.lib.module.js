import { initializeScrollReveal } from "./js/scroll-reveal.js";

let loading = false;

function setLoading(value) {
    loading = value;
    const indicator = document.getElementById("navigation-loader-indicator");
    if (indicator) indicator.hidden = !value;

    const content = document.getElementById("contenido");
    if (value) content?.setAttribute("aria-busy", "true");
    else content?.removeAttribute("aria-busy");
}

// Also used after C# approves leaving an administrative form.
export function showNavigationLoading() { setLoading(true); }

// Browser navigation events are needed before a static SSR response reaches Razor.
export function afterWebStarted(blazor) {
    initializeScrollReveal(blazor);

    blazor.addEventListener("enhancednavigationstart", () => setLoading(true));
    blazor.addEventListener("enhancednavigationend", () => setLoading(false));
    // A streaming update may replace the main element before navigation ends.
    blazor.addEventListener("enhancedload", () => {
        if (loading) document.getElementById("contenido")?.setAttribute("aria-busy", "true");
    });

    // The admin shell intentionally uses full document navigation.
    document.addEventListener("click", event => {
        if (event.defaultPrevented || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        const link = event.target instanceof Element ? event.target.closest(".admin-shell a[href]") : null;
        if (!link || link.hasAttribute("download") || (link.target && link.target.toLowerCase() !== "_self")) return;
        const destination = new URL(link.href, document.baseURI);
        if (destination.origin !== location.origin || !["http:", "https:"].includes(destination.protocol)) return;
        if (destination.pathname === location.pathname && destination.search === location.search && destination.hash) return;
        queueMicrotask(() => { if (!event.defaultPrevented) setLoading(true); });
    });

    // Catalogue filters intentionally use a native GET instead of enhanced forms.
    document.addEventListener("submit", event => {
        if (!(event.target instanceof HTMLFormElement) || !event.target.hasAttribute("data-navigation-loader")) return;
        const target = event.submitter?.formTarget || event.target.target;
        if (target && target !== "_self") return;
        queueMicrotask(() => {
            if (!event.defaultPrevented) setLoading(true);
        });
    });

    // Reset restored documents and failed requests without suppressing errors.
    window.addEventListener("pageshow", () => setLoading(false));
    window.addEventListener("pagehide", () => setLoading(false));
    window.addEventListener("unhandledrejection", () => setLoading(false));
}

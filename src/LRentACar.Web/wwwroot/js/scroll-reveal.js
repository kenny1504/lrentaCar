// Viewport/focus interop only. SSR cards stay visible until this module observes them.
export function initializeScrollReveal(blazor) {
    const selector = "[data-scroll-reveal]";
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
    const pending = new Set();
    const completed = new WeakSet();
    const observer = "IntersectionObserver" in window
        ? new IntersectionObserver(entries => {
            for (const entry of entries) {
                if (entry.isIntersecting && pending.has(entry.target)) {
                    finish(entry.target, !reducedMotion.matches);
                }
            }
        }, { rootMargin: "0px 0px -24px 0px", threshold: 0 })
        : null;

    function finish(card, animate = false) {
        pending.delete(card);
        observer?.unobserve(card);
        completed.add(card);
        card.dataset.scrollReveal = animate ? "revealed" : "complete";
    }

    function refresh() {
        // Enhanced navigation can reuse elements while resetting their attributes.
        // Reobserve every pending card, including those whose SSR marker was restored.
        observer?.disconnect();
        for (const card of pending) {
            if (!card.isConnected || !card.hasAttribute("data-scroll-reveal")) pending.delete(card);
        }

        const animate = observer !== null && !reducedMotion.matches;
        const cards = [...document.querySelectorAll(selector)].map(card => ({
            card,
            belowViewport: !completed.has(card) && card.getBoundingClientRect().top >= window.innerHeight
        }));

        for (const { card, belowViewport } of cards) {
            if (completed.has(card)) {
                if (!animate || card.dataset.scrollReveal !== "revealed") card.dataset.scrollReveal = "complete";
            } else if (!animate || !belowViewport || card.contains(document.activeElement)) {
                finish(card, animate && pending.has(card) && !card.contains(document.activeElement));
            } else {
                pending.add(card);
                card.dataset.scrollReveal = "pending";
                observer.observe(card);
            }
        }
    }

    document.addEventListener("focusin", event => {
        const card = event.target instanceof Element ? event.target.closest(selector) : null;
        if (card) finish(card);
    });
    document.addEventListener("animationend", event => {
        if (event.animationName === "scroll-reveal" && event.target instanceof HTMLElement
            && event.target.dataset.scrollReveal === "revealed") finish(event.target);
    });
    reducedMotion.addEventListener("change", refresh);
    window.addEventListener("pageshow", refresh);
    window.addEventListener("beforeprint", () => document.querySelectorAll(selector).forEach(card => finish(card)));
    blazor.addEventListener("enhancedload", refresh);
    refresh();
}

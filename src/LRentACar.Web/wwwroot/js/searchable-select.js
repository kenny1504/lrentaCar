// Browser-only keyboard defaults, focus and popup geometry. Options, filtering and selection stay in C#.
export function create(root, trigger, component) {
    const events = new AbortController();
    let disposed = false, activeOption, composing = false, layoutFrame;

    function isOpen() { return root.dataset.open === "true"; }
    function dismiss() {
        if (!disposed && isOpen()) component.invokeMethodAsync("OnBrowserDismiss");
    }

    function positionPanel() {
        layoutFrame = undefined;
        if (disposed || !isOpen()) return;
        const panel = root.querySelector(".searchable-select-panel");
        if (!panel) return;
        const viewport = window.visualViewport;
        let top = viewport?.offsetTop ?? 0;
        let bottom = top + (viewport?.height ?? window.innerHeight);
        // The client picker is also used inside a scrolling customer dialog.
        // Respect that visible region as well as the visual viewport/keyboard.
        for (let ancestor = root.parentElement; ancestor; ancestor = ancestor.parentElement) {
            if (!/(auto|scroll|hidden|clip)/.test(getComputedStyle(ancestor).overflowY)) continue;
            const clip = ancestor.getBoundingClientRect();
            top = Math.max(top, clip.top);
            bottom = Math.min(bottom, clip.bottom);
        }
        const anchor = trigger.getBoundingClientRect();
        if (anchor.bottom <= top || anchor.top >= bottom) { dismiss(); return; }
        const options = panel.querySelector(".searchable-select-options");
        const searchHeight = panel.querySelector(".searchable-select-search").getBoundingClientRect().height;
        const statusHeight = panel.querySelector(".searchable-select-status").getBoundingClientRect().height;
        const listHeight = Math.min(options.scrollHeight, 256, (bottom - top) * .4);
        const desiredHeight = searchHeight + statusHeight + listHeight + 2;
        const above = Math.max(0, anchor.top - top - 8);
        const below = Math.max(0, bottom - anchor.bottom - 8);
        const openAbove = below < desiredHeight && above > below;
        // These values are measured browser geometry, rather than visual tokens.
        root.dataset.placement = openAbove ? "top" : "bottom";
        root.style.setProperty("--select-available-height", `${Math.floor(openAbove ? above : below)}px`);
        const active = activeOption ? document.getElementById(activeOption) : null;
        if (active) {
            // Scroll the result list only; scrollIntoView could move the whole form.
            const listBounds = options.getBoundingClientRect();
            const optionBounds = active.getBoundingClientRect();
            if (optionBounds.top < listBounds.top) options.scrollTop -= listBounds.top - optionBounds.top;
            else if (optionBounds.bottom > listBounds.bottom) options.scrollTop += optionBounds.bottom - listBounds.bottom;
        }
    }

    function queuePosition() {
        if (!disposed && isOpen() && layoutFrame === undefined) layoutFrame = requestAnimationFrame(positionPanel);
    }

    root.addEventListener("compositionstart", () => { composing = true; }, { signal: events.signal });
    root.addEventListener("compositionend", () => { composing = false; }, { signal: events.signal });

    root.addEventListener("keydown", event => {
        if (trigger.matches(":disabled")) { event.stopPropagation(); dismiss(); return; }
        const search = event.target.matches('input[role="combobox"]');
        if (!search && event.target !== trigger) return;
        // Keep candidate navigation/confirmation entirely inside the IME.
        // Do not prevent the native key; only withhold the delegated Blazor handler.
        if (composing || event.isComposing || event.keyCode === 229) { event.stopPropagation(); return; }
        if (event.ctrlKey || event.metaKey) return;
        const navigating = ["ArrowDown", "ArrowUp", "Escape"].includes(event.key);
        const edge = ["Home", "End"].includes(event.key) && (!search || !event.target.value || root.dataset.active === "true");
        if (navigating || edge || (search && event.key === "Enter")) event.preventDefault();
        // Escape belongs to this popup, rather than its enclosing customer dialog.
        if (event.key === "Escape" && isOpen()) {
            event.stopPropagation();
            component.invokeMethodAsync("OnBrowserCancel");
        }
    }, { capture: true, signal: events.signal });

    root.addEventListener("pointerdown", event => {
        if (event.target.closest('[role="option"]')) event.preventDefault();
    }, { signal: events.signal });
    document.addEventListener("pointerdown", event => {
        if (!root.contains(event.target)) dismiss();
    }, { capture: true, signal: events.signal });
    document.addEventListener("focusin", event => {
        if (!root.contains(event.target)) dismiss();
    }, { signal: events.signal });
    document.addEventListener("scroll", queuePosition, { capture: true, passive: true, signal: events.signal });
    window.addEventListener("resize", queuePosition, { passive: true, signal: events.signal });
    window.visualViewport?.addEventListener("resize", queuePosition, { passive: true, signal: events.signal });
    window.visualViewport?.addEventListener("scroll", queuePosition, { passive: true, signal: events.signal });

    return {
        sync(open, focusSearch, activeId) {
            if (disposed) return;
            if (!open || trigger.matches(":disabled")) {
                activeOption = undefined;
                if (open) dismiss();
                return;
            }
            if (focusSearch) root.querySelector('input[role="combobox"]')?.focus({ preventScroll: true });
            activeOption = activeId;
            queuePosition();
        },
        dispose() {
            disposed = true;
            events.abort();
            if (layoutFrame !== undefined) cancelAnimationFrame(layoutFrame);
        }
    };
}

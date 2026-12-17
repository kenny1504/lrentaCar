// Native dialog, keyboard and focus behavior only. C# owns drafts and all validation.
export function create(dialog, component) {
    const events = new AbortController();
    let disposed = false, returnFocus;
    function close() {
        if (dialog.open) dialog.close();
        if (returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
    }
    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        if (!disposed) component.invokeMethodAsync("RequestClose");
    }, { signal: events.signal });
    dialog.addEventListener("keydown", event => {
        if (event.key === "Tab" && !event.altKey && !event.ctrlKey && !event.metaKey) {
            const controls = [...dialog.querySelectorAll("button,input,textarea,select,a[href],[tabindex]")]
                .filter(control => !control.matches(":disabled") && control.tabIndex >= 0 &&
                    control.getClientRects().length > 0 && getComputedStyle(control).visibility !== "hidden");
            const first = controls[0], last = controls.at(-1);
            const active = document.activeElement;
            if (event.shiftKey && (active === first || !controls.includes(active))) {
                event.preventDefault();
                last?.focus({ preventScroll: true });
            } else if (!event.shiftKey && (active === last || !controls.includes(active))) {
                event.preventDefault();
                first?.focus({ preventScroll: true });
            }
            return;
        }
        if (event.key === "Enter" && !event.altKey && !event.ctrlKey && !event.metaKey && !event.shiftKey &&
            event.target instanceof HTMLInputElement && event.target.hasAttribute("data-charge-amount")) {
            event.preventDefault();
            component.invokeMethodAsync("RequestSave");
        }
    }, { signal: events.signal });
    const removal = new MutationObserver(() => { if (!dialog.isConnected) dispose(); });
    removal.observe(document.body, { childList: true, subtree: true });
    function dispose() {
        if (disposed) return;
        disposed = true; events.abort(); removal.disconnect(); close();
    }
    return {
        sync(open, requestedFocus) {
            if (disposed) return;
            if (requestedFocus instanceof HTMLElement && requestedFocus.isConnected) returnFocus = requestedFocus;
            if (!open) { if (dialog.open) close(); return; }
            if (!dialog.open) {
                returnFocus ??= document.activeElement;
                dialog.showModal();
                dialog.querySelector("[data-charge-title]")?.focus({ preventScroll: true });
            }
        },
        dispose
    };
}

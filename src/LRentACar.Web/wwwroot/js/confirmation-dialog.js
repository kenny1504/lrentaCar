// Native modal interop only. C# retains confirmation, cancellation and busy rules.
export function create(dialog, component) {
    const events = new AbortController();
    let busy = false, disposed = false, returnFocus, overflow;

    function unlockScroll() {
        if (overflow === undefined) return;
        document.documentElement.style.overflow = overflow;
        overflow = undefined;
    }

    function close() {
        if (dialog.open) dialog.close();
        unlockScroll();
        if (returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
        returnFocus = undefined;
    }

    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        if (!busy && !disposed) component.invokeMethodAsync("OnBrowserCancel");
    }, { signal: events.signal });
    dialog.addEventListener("keydown", event => {
        if (event.key !== "Tab" || event.altKey || event.ctrlKey || event.metaKey) return;
        const buttons = [...dialog.querySelectorAll("button:not(:disabled)")]
            .filter(button => button.getClientRects().length > 0);
        const first = buttons[0], last = buttons.at(-1);
        if (event.shiftKey && document.activeElement === first) {
            event.preventDefault();
            last?.focus({ preventScroll: true });
        } else if (!event.shiftKey && document.activeElement === last) {
            event.preventDefault();
            first?.focus({ preventScroll: true });
        }
    }, { signal: events.signal });

    // Enhanced navigation can detach the root before the server disposes it.
    const removal = new MutationObserver(() => { if (!dialog.isConnected) dispose(); });
    removal.observe(document.body, { childList: true, subtree: true });

    function dispose() {
        if (disposed) return;
        disposed = true;
        events.abort();
        removal.disconnect();
        close();
    }

    return {
        sync(open, nextBusy, requestedFocus) {
            if (disposed) return;
            busy = nextBusy;
            if (!open) {
                if (dialog.open) {
                    if (requestedFocus instanceof HTMLElement && requestedFocus.isConnected) returnFocus = requestedFocus;
                    close();
                }
                return;
            }
            if (requestedFocus instanceof HTMLElement && requestedFocus.isConnected) returnFocus = requestedFocus;
            if (!dialog.open) {
                returnFocus ??= document.activeElement;
                overflow = document.documentElement.style.overflow;
                document.documentElement.style.overflow = "hidden";
                dialog.showModal();
                dialog.querySelector("[data-dialog-cancel]")?.focus({ preventScroll: true });
            }
        },
        dispose
    };
}

// Browser-only dialog behavior; validation, saving and cancellation stay in C#.
export function create(dialog, component) {
    const events = new AbortController();
    const returnFocus = document.activeElement;
    let busy = false;
    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        if (!busy) component.invokeMethodAsync("RequestClose");
    }, { signal: events.signal });
    dialog.showModal();
    dialog.querySelector("[data-dialog-title]")?.focus({ preventScroll: true });
    return {
        sync(nextBusy) { busy = nextBusy; },
        dispose() {
            events.abort();
            dialog.close();
            if (returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
        }
    };
}

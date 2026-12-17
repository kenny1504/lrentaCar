// Native dialog and focus interop only. Country data, search and phone rules stay in C#.
export function create(dialog, component) {
    const events = new AbortController();
    let disposed = false, returnFocus, previousOverflow;

    function close() {
        if (dialog.open) dialog.close();
        if (previousOverflow !== undefined) {
            document.documentElement.style.overflow = previousOverflow;
            previousOverflow = undefined;
        }
        if (returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
        returnFocus = undefined;
    }

    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        if (!disposed) component.invokeMethodAsync("OnBrowserCancel");
    }, { signal: events.signal });
    dialog.addEventListener("click", event => {
        if (event.target !== dialog) return;
        const rect = dialog.getBoundingClientRect();
        if (event.clientX < rect.left || event.clientX > rect.right || event.clientY < rect.top || event.clientY > rect.bottom)
            component.invokeMethodAsync("OnBrowserCancel");
    }, { signal: events.signal });
    dialog.addEventListener("keydown", event => {
        // Search must never submit the surrounding contact/admin/reservation form.
        if (event.key === "Enter" && event.target.matches('input[type="search"]')) event.preventDefault();
    }, { signal: events.signal });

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
        sync(open, trigger) {
            if (disposed) return;
            if (!open) { if (dialog.open) close(); return; }
            if (dialog.open) return;
            returnFocus = trigger;
            previousOverflow = document.documentElement.style.overflow;
            document.documentElement.style.overflow = "hidden";
            dialog.showModal();
            dialog.querySelector('input[type="search"]')?.focus({ preventScroll: true });
        },
        dispose
    };
}

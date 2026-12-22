// Native modal and keyboard focus only; availability and month selection stay in C#.
export function create(dialog, component) {
    const events = new AbortController();
    let returnFocus;
    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        component.invokeMethodAsync("RequestClose");
    }, { signal: events.signal });
    dialog.addEventListener("keydown", event => {
        if (event.key === "Tab" && !event.altKey && !event.ctrlKey && !event.metaKey) {
            const controls = [...dialog.querySelectorAll("a[href], button:not(:disabled), input:not(:disabled), select:not(:disabled), textarea:not(:disabled)")]
                .filter(control => control.tabIndex >= 0 && control.getClientRects().length > 0);
            const first = controls[0], last = controls.at(-1);
            if (event.shiftKey && (document.activeElement === first || document.activeElement.matches("[data-dialog-title]"))) {
                event.preventDefault();
                last?.focus({ preventScroll: true });
            } else if (!event.shiftKey && document.activeElement === last) {
                event.preventDefault();
                first?.focus({ preventScroll: true });
            }
            return;
        }
        const day = event.target.closest(".availability-day");
        if (!day || event.altKey || event.ctrlKey || event.metaKey) return;
        const days = [...dialog.querySelectorAll(".availability-day:not(:disabled)")];
        const index = days.indexOf(day);
        const offset = { ArrowLeft: -1, ArrowRight: 1, ArrowUp: -7, ArrowDown: 7 }[event.key];
        if (offset === undefined) return;
        event.preventDefault();
        days[Math.max(0, Math.min(days.length - 1, index + offset))]?.focus();
    }, { signal: events.signal });
    function close() {
        if (!dialog.open) return;
        dialog.close();
        if (returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
    }
    function dispose() { events.abort(); removal.disconnect(); close(); }
    const removal = new MutationObserver(() => { if (!dialog.isConnected) dispose(); });
    removal.observe(document.body, { childList: true, subtree: true });
    return {
        sync(open) {
            if (!open) { close(); return; }
            if (!dialog.open) {
                returnFocus = document.activeElement;
                dialog.showModal();
                dialog.querySelector("[data-dialog-title]")?.focus({ preventScroll: true });
            }
        },
        dispose
    };
}

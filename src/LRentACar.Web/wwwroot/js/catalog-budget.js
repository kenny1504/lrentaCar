import { focusFirstInvalid } from "./ui-accessibility.js";

// Native modal, focus and scrolling only. Razor owns draft values and validation.
export function create(dialog, component) {
    const events = new AbortController();
    let disposed = false, returnFocus, overflow;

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

    function requestCancel() {
        if (!disposed) component.invokeMethodAsync("CancelBudgetFromBrowser");
    }

    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        requestCancel();
    }, { signal: events.signal });

    dialog.addEventListener("click", event => {
        if (event.target !== dialog) return;
        const bounds = dialog.getBoundingClientRect();
        if (event.clientX < bounds.left || event.clientX > bounds.right
            || event.clientY < bounds.top || event.clientY > bounds.bottom) requestCancel();
    }, { signal: events.signal });

    dialog.addEventListener("keydown", event => {
        if (event.key !== "Tab" || event.altKey || event.ctrlKey || event.metaKey) return;
        const controls = [...dialog.querySelectorAll(
            "a[href], button:not(:disabled), input:not(:disabled):not([type='hidden']), select:not(:disabled), textarea:not(:disabled), [tabindex]:not([tabindex='-1'])"
        )].filter(element => element.getClientRects().length > 0);
        const first = controls[0], last = controls.at(-1);
        if (event.shiftKey && document.activeElement === first) {
            event.preventDefault();
            last?.focus({ preventScroll: true });
        } else if (!event.shiftKey && document.activeElement === last) {
            event.preventDefault();
            first?.focus({ preventScroll: true });
        }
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
            if (!open) {
                if (dialog.open) close();
                return;
            }
            if (trigger instanceof HTMLElement && trigger.isConnected) returnFocus = trigger;
            if (dialog.open) return;
            returnFocus ??= document.activeElement;
            overflow = document.documentElement.style.overflow;
            document.documentElement.style.overflow = "hidden";
            dialog.showModal();
            dialog.querySelector("[data-budget-close]")?.focus({ preventScroll: true });
        },
        focusInvalid() { focusFirstInvalid(dialog.id); },
        dispose
    };
}

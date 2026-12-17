// Browser interop only: native modal focus/scroll, scoped keyboard defaults,
// image load state and thumbnail visibility. Selection and swipe remain in C#.
export function create(root, component) {
    const events = new AbortController();
    const dialog = root.querySelector("[data-explore-lightbox]");
    let imageEvents, image, photoId, revision, imageStatus, timeout;
    let returnFocus, scrollStyle, closeRequested = false, disposed = false;
    const invoke = (method, ...args) => {
        if (!disposed && root.isConnected) return component.invokeMethodAsync(method, ...args);
    };

    root.addEventListener("keydown", event => {
        if (event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) return;
        const scope = event.target.closest("[data-explore-carousel-keys]");
        if (!scope || !root.contains(scope) || !["ArrowLeft", "ArrowRight", "Home", "End"].includes(event.key)) return;
        event.preventDefault();
        invoke("OnKeyboard", event.key, !!event.target.closest("[data-explore-carousel-thumb]"));
    }, { signal: events.signal });

    function unlockScroll() {
        if (!scrollStyle) return;
        if (scrollStyle.value) document.documentElement.style.setProperty("overflow", scrollStyle.value, scrollStyle.priority);
        else document.documentElement.style.removeProperty("overflow");
        scrollStyle = undefined;
    }

    function restoreFocus() {
        const previousFocus = returnFocus;
        returnFocus = undefined;
        if (!previousFocus) return;
        if (previousFocus.isConnected && !previousFocus.disabled) previousFocus.focus({ preventScroll: true });
        else if (root.isConnected) root.querySelector(".explore-carousel-stage")?.focus({ preventScroll: true });
    }

    function closeLightbox() {
        if (dialog?.open) dialog.close();
        unlockScroll();
        restoreFocus();
    }

    dialog?.addEventListener("close", () => {
        closeRequested = true;
        unlockScroll();
        restoreFocus();
        invoke("OnLightboxClosed");
    }, { signal: events.signal });

    function syncLightbox(open) {
        if (!dialog) return;
        if (!open) {
            if (dialog.open) closeLightbox();
            closeRequested = false;
            return;
        }
        if (dialog.open || closeRequested) return;
        returnFocus = document.activeElement;
        dialog.showModal();
        scrollStyle = {
            value: document.documentElement.style.getPropertyValue("overflow"),
            priority: document.documentElement.style.getPropertyPriority("overflow")
        };
        document.documentElement.style.setProperty("overflow", "hidden");
    }

    function reportImage(loaded) {
        const status = `${photoId}:${revision}:${loaded}`;
        if (status === imageStatus) return;
        imageStatus = status;
        clearTimeout(timeout);
        invoke("OnImageState", photoId, revision, loaded);
    }

    function checkImage() {
        if (image?.complete) reportImage(image.naturalWidth > 0);
    }

    // Enhanced navigation can remove the component before server disposal arrives.
    const removal = new MutationObserver(() => { if (!root.isConnected) dispose(); });
    removal.observe(document.body, { childList: true, subtree: true });

    function dispose() {
        if (disposed) return;
        disposed = true;
        clearTimeout(timeout);
        imageEvents?.abort();
        events.abort();
        removal.disconnect();
        closeLightbox();
    }

    return {
        sync(nextPhotoId, nextRevision, focusThumbnail, open, focusStage) {
            if (disposed) return;
            syncLightbox(open);
            const nextImage = root.querySelector(dialog?.open ? "[data-explore-lightbox-image]" : "[data-explore-carousel-image]");
            if (image !== nextImage || photoId !== nextPhotoId || revision !== nextRevision) {
                clearTimeout(timeout);
                imageEvents?.abort();
                imageEvents = new AbortController();
                image = nextImage;
                photoId = nextPhotoId;
                revision = nextRevision;
                imageStatus = undefined;
                if (image) {
                    image.addEventListener("load", checkImage, { signal: imageEvents.signal });
                    image.addEventListener("error", () => reportImage(false), { signal: imageEvents.signal });
                    if (image.complete) checkImage();
                    else timeout = setTimeout(() => reportImage(false), 15000);
                }
            }
            const selected = root.querySelector("[data-explore-carousel-thumb][aria-pressed='true']");
            const strip = root.querySelector("[data-explore-carousel-thumbnails]");
            if (selected && strip) {
                const selectedBounds = selected.getBoundingClientRect();
                const stripBounds = strip.getBoundingClientRect();
                const left = selectedBounds.left - stripBounds.left + strip.scrollLeft - strip.clientLeft;
                const right = left + selectedBounds.width;
                if (left < strip.scrollLeft) strip.scrollLeft = left;
                else if (right > strip.scrollLeft + strip.clientWidth) strip.scrollLeft = right - strip.clientWidth;
                if (focusThumbnail && !dialog?.open) selected.focus({ preventScroll: true });
            }
            if (focusStage) root.querySelector(dialog?.open ? "[data-explore-lightbox-stage]" : ".explore-carousel-stage")?.focus({ preventScroll: true });
        },
        dispose
    };
}

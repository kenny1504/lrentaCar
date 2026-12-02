// Browser-only interop: native modal focus, scroll locking and high-frequency
// pointer gestures. Photo selection and zoom controls remain in the Razor component.
export function create(dialog, viewport, image, component) {
    const events = new AbortController();
    const pointers = new Map();
    let photoId, zoomRevision, zoom = 1, x = 0, y = 0, bounds = { width: 0, height: 0, imageWidth: 0, imageHeight: 0 };
    let gesture, pinched = false, returnFocus, scrollStyle, disposed = false, imageStatus;
    const invoke = (method, ...args) => {
        if (!disposed && dialog.isConnected) return component.invokeMethodAsync(method, ...args);
    };
    const on = (target, name, handler) => target.addEventListener(name, handler, { signal: events.signal });

    function measure() {
        const { width, height } = viewport.getBoundingClientRect();
        const ratio = image.naturalWidth && image.naturalHeight ? Math.min(width / image.naturalWidth, height / image.naturalHeight) : 0;
        bounds = { width, height, imageWidth: image.naturalWidth * ratio, imageHeight: image.naturalHeight * ratio };
        paint();
    }

    function paint() {
        const limitX = Math.max(0, (bounds.imageWidth * zoom - bounds.width) / 2);
        const limitY = Math.max(0, (bounds.imageHeight * zoom - bounds.height) / 2);
        x = Math.max(-limitX, Math.min(limitX, x));
        y = Math.max(-limitY, Math.min(limitY, y));
        image.style.transform = `translate(${x}px, ${y}px) scale(${zoom})`;
        viewport.classList.toggle("is-zoomed", zoom > 1);
    }

    function reportImage() {
        if (!dialog.open || !image.complete) return;
        const loaded = image.naturalWidth > 0;
        const status = `${photoId}:${loaded}`;
        if (status === imageStatus) return;
        imageStatus = status;
        invoke("OnImageState", photoId, loaded);
        measure();
    }

    function unlockScroll() {
        if (scrollStyle === undefined) return;
        document.documentElement.style.overflow = scrollStyle;
        scrollStyle = undefined;
    }

    function close() {
        if (dialog.open) dialog.close();
        unlockScroll();
        pointers.clear();
        gesture = undefined;
        if (returnFocus?.isConnected) returnFocus.focus({ preventScroll: true });
    }

    on(dialog, "close", () => { unlockScroll(); invoke("OnBrowserAction", "close"); });
    on(dialog, "cancel", event => {
        event.preventDefault();
        close();
    });
    on(dialog, "keydown", event => {
        if (event.altKey || event.ctrlKey || event.metaKey) return;
        if (zoom > 1 && ["ArrowLeft", "ArrowRight", "ArrowUp", "ArrowDown"].includes(event.key)) {
            event.preventDefault();
            if (event.key === "ArrowLeft") x += 64;
            if (event.key === "ArrowRight") x -= 64;
            if (event.key === "ArrowUp") y += 64;
            if (event.key === "ArrowDown") y -= 64;
            paint();
            return;
        }
        const action = { ArrowLeft: "previous", ArrowRight: "next", "+": "zoomIn", "=": "zoomIn", "-": "zoomOut", "0": "reset" }[event.key];
        if (action) { event.preventDefault(); invoke("OnBrowserAction", action); }
    });
    on(image, "load", reportImage);
    on(image, "error", reportImage);
    on(viewport, "dblclick", () => invoke("OnBrowserAction", zoom > 1 ? "reset" : "zoomIn"));

    function startGesture() {
        const points = [...pointers.values()];
        if (points.length >= 2) {
            pinched = true;
            gesture = { distance: Math.hypot(points[0].x - points[1].x, points[0].y - points[1].y), zoom };
        } else if (points.length === 1) {
            gesture = { startX: points[0].x, startY: points[0].y, x, y, zoom };
        }
    }

    on(viewport, "pointerdown", event => {
        if (event.button !== 0 || event.target.closest("button")) return;
        viewport.setPointerCapture(event.pointerId);
        if (!pointers.size) pinched = false;
        pointers.set(event.pointerId, { x: event.clientX, y: event.clientY });
        startGesture();
    });
    on(viewport, "pointermove", event => {
        if (!pointers.has(event.pointerId) || !gesture) return;
        pointers.set(event.pointerId, { x: event.clientX, y: event.clientY });
        if (pointers.size >= 2) {
            const points = [...pointers.values()];
            const distance = Math.hypot(points[0].x - points[1].x, points[0].y - points[1].y);
            if (gesture.distance > 0) zoom = Math.max(1, Math.min(4, gesture.zoom * distance / gesture.distance));
        } else if (zoom > 1) {
            x = gesture.x + event.clientX - gesture.startX;
            y = gesture.y + event.clientY - gesture.startY;
        }
        paint();
    });

    function endPointer(event) {
        if (!pointers.has(event.pointerId)) return;
        const swipe = event.type === "pointerup" && !pinched && gesture?.zoom === 1 && zoom === 1;
        const dx = event.clientX - (gesture?.startX ?? event.clientX);
        const dy = event.clientY - (gesture?.startY ?? event.clientY);
        pointers.delete(event.pointerId);
        if (viewport.hasPointerCapture(event.pointerId)) viewport.releasePointerCapture(event.pointerId);
        if (swipe && Math.abs(dx) > 55 && Math.abs(dx) > Math.abs(dy) * 1.5)
            invoke("OnBrowserAction", dx < 0 ? "next" : "previous");
        if (pointers.size) startGesture();
        else {
            gesture = undefined;
            if (pinched) invoke("OnGestureZoom", photoId, zoomRevision, Math.round(zoom * 100) / 100);
        }
    }
    on(viewport, "pointerup", endPointer);
    on(viewport, "pointercancel", endPointer);
    on(viewport, "lostpointercapture", endPointer);

    const resize = new ResizeObserver(measure);
    resize.observe(viewport);
    // Enhanced navigation can remove an interactive root before DisposeAsync
    // reaches this browser; restore scroll and release every listener locally.
    const removal = new MutationObserver(() => { if (!dialog.isConnected) dispose(); });
    removal.observe(document.body, { childList: true, subtree: true });

    function dispose() {
        if (disposed) return;
        disposed = true;
        events.abort();
        resize.disconnect();
        removal.disconnect();
        close();
    }

    return {
        sync(open, nextPhotoId, nextZoom, nextZoomRevision) {
            if (disposed) return;
            if (!open) { if (dialog.open) close(); return; }
            if (!dialog.open) {
                returnFocus = document.activeElement;
                scrollStyle = document.documentElement.style.overflow;
                document.documentElement.style.overflow = "hidden";
                dialog.showModal();
                x = y = 0;
                imageStatus = undefined;
            }
            if (photoId !== nextPhotoId) {
                photoId = nextPhotoId;
                x = y = 0;
                imageStatus = undefined;
                pointers.clear();
                gesture = undefined;
            }
            // Gesture acknowledgements and image-load renders must not overwrite
            // a newer local pinch. Only an explicit C# zoom command changes this revision.
            if (zoomRevision !== nextZoomRevision) {
                zoomRevision = nextZoomRevision;
                zoom = nextZoom;
                if (pointers.size) startGesture();
            }
            if (zoom === 1) x = y = 0;
            measure();
            reportImage();
        },
        retry() {
            imageStatus = undefined;
            const source = image.getAttribute("src");
            image.removeAttribute("src");
            image.setAttribute("src", source);
        },
        dispose
    };
}

// DOM focus only. Razor owns validation and decides when a submitted form failed.
export function focusFirstInvalid(formId) {
    const form = document.getElementById(formId);
    if (!form) return;
    const fields = form.elements ? [...form.elements] : [...form.querySelectorAll("input, select, textarea, button")];
    const invalid = fields.find(element => element instanceof HTMLElement
        && element.matches("[aria-invalid='true'], .invalid, :invalid")
        && !element.matches(":disabled, [hidden]") && element.getClientRects().length > 0);
    if (!invalid) return;
    invalid.focus({ preventScroll: true });
    invalid.scrollIntoView({ block: "nearest", behavior: "instant" });
}

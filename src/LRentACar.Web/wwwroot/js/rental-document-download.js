// Browser download only. Document data, authorization and PDF composition stay on the server.
export async function download(url, filename) {
    const response = await fetch(url, { credentials: "same-origin", cache: "no-store", signal: AbortSignal.timeout(60000) });
    if (!response.ok || !response.headers.get("Content-Type")?.startsWith("application/pdf")) return false;
    const blob = await response.blob();
    if (!blob.size) return false;
    const objectUrl = URL.createObjectURL(blob);
    const link = document.createElement("a");
    link.href = objectUrl;
    link.download = filename;
    document.body.append(link);
    try { link.click(); }
    finally {
        link.remove();
        // Allow the browser to start reading the file before releasing its URL.
        setTimeout(() => URL.revokeObjectURL(objectUrl), 30000);
    }
    return true;
}

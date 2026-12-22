using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class CustomerDocumentEndpoints
{
    public static IEndpointConventionBuilder MapCustomerDocuments(this IEndpointRouteBuilder endpoints)
    {
        var documents = endpoints.MapGroup("/admin/clientes/documentos")
            .RequireAuthorization(policy => policy.RequireRole("Administrator"));
        documents.MapGet("/{documentId:guid}", DownloadAsync);
        documents.MapGet("/{documentId:guid}/preview", PreviewAsync);
        return documents;
    }

    private static Task<IResult> DownloadAsync(Guid documentId, HttpContext context, ICustomerDocumentService documents) =>
        ReadAsync(documentId, context, documents, preview: false);

    private static Task<IResult> PreviewAsync(Guid documentId, HttpContext context, ICustomerDocumentService documents) =>
        ReadAsync(documentId, context, documents, preview: true);

    private static async Task<IResult> ReadAsync(Guid documentId, HttpContext context, ICustomerDocumentService documents, bool preview)
    {
        context.Response.Headers.CacheControl = "private, no-store";
        context.Response.Headers.Pragma = "no-cache";
        context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'";
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow, noarchive";
        CustomerDocumentFile? file;
        try { file = await documents.OpenReadAsync(documentId, context.RequestAborted); }
        catch (CatalogValidationException exception)
        {
            return Results.Problem(detail: exception.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        if (file is null) return Results.NotFound();
        if (preview && file.ContentType is not ("image/jpeg" or "image/png"))
        {
            await file.DisposeAsync();
            return Results.StatusCode(StatusCodes.Status415UnsupportedMediaType);
        }
        if (preview) context.Response.Headers.ContentDisposition = "inline";
        context.Response.ContentLength = file.Length;
        return Results.Stream(async output =>
        {
            await using (file)
                await file.Content.CopyToAsync(output, context.RequestAborted);
        }, file.ContentType, preview ? null : file.FileName);
    }
}

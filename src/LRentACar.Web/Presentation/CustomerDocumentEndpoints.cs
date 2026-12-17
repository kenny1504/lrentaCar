using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class CustomerDocumentEndpoints
{
    public static IEndpointConventionBuilder MapCustomerDocuments(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/admin/clientes/documentos/{documentId:guid}", DownloadAsync)
            .RequireAuthorization(policy => policy.RequireRole("Administrator"));

    private static async Task<IResult> DownloadAsync(Guid documentId, HttpContext context, ICustomerDocumentService documents)
    {
        CustomerDocumentFile? file;
        try { file = await documents.OpenReadAsync(documentId, context.RequestAborted); }
        catch (CatalogValidationException exception)
        {
            return Results.Problem(detail: exception.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        if (file is null) return Results.NotFound();
        context.Response.Headers.CacheControl = "private, no-store";
        context.Response.Headers.Pragma = "no-cache";
        context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'";
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow, noarchive";
        context.Response.ContentLength = file.Length;
        return Results.Stream(async output =>
        {
            await using (file)
                await file.Content.CopyToAsync(output, context.RequestAborted);
        }, file.ContentType, file.FileName);
    }
}

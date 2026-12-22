using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class RentalEvidenceEndpoints
{
    public static IEndpointConventionBuilder MapRentalEvidence(this IEndpointRouteBuilder endpoints)
    {
        var evidence = endpoints.MapGroup("/admin/contrataciones/{rentalId:guid}/evidencias")
            .RequireAuthorization(policy => policy.RequireRole("Administrator"));
        evidence.MapGet("/{photoId:guid}", DownloadAsync);
        evidence.MapGet("/{photoId:guid}/preview", PreviewAsync);
        return evidence;
    }

    private static Task<IResult> DownloadAsync(Guid rentalId, Guid photoId, HttpContext context, IRentalEvidenceService evidence) =>
        ReadAsync(rentalId, photoId, context, evidence, preview: false);

    private static Task<IResult> PreviewAsync(Guid rentalId, Guid photoId, HttpContext context, IRentalEvidenceService evidence) =>
        ReadAsync(rentalId, photoId, context, evidence, preview: true);

    private static async Task<IResult> ReadAsync(Guid rentalId, Guid photoId, HttpContext context,
        IRentalEvidenceService evidence, bool preview)
    {
        context.Response.Headers.CacheControl = "private, no-store";
        context.Response.Headers.Pragma = "no-cache";
        context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'";
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow, noarchive";
        RentalEvidenceFile? file;
        try { file = await evidence.OpenReadAsync(rentalId, photoId, context.RequestAborted); }
        catch (CatalogValidationException exception)
        {
            return Results.Problem(detail: exception.Message, statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        if (file is null) return Results.NotFound();
        if (file.ContentType is not ("image/jpeg" or "image/png" or "image/webp"))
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

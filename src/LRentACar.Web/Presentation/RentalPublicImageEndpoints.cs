using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class RentalPublicImageEndpoints
{
    public static IEndpointConventionBuilder MapRentalPublicImages(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/contratacion/{token}/imagenes/{photoId:guid}", ReadAsync)
            .AllowAnonymous().RequireRateLimiting(RentalPublicAccessSecurity.RateLimitPolicy);

    private static async Task<IResult> ReadAsync(string token, Guid photoId, HttpContext context,
        IRentalPublicAccessService rentals, ILoggerFactory loggerFactory)
    {
        context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'";
        PublicRentalImageFile? file;
        try { file = await rentals.GetImageAsync(token, photoId, context.RequestAborted); }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            return Results.StatusCode(499);
        }
        catch (Exception exception)
        {
            loggerFactory.CreateLogger("RentalPublicImage").LogError("Unable to read public rental image ({ExceptionType}).", exception.GetType().Name);
            return Results.Text(RentalPublicText.Get("LoadErrorMessage"), statusCode: StatusCodes.Status503ServiceUnavailable);
        }
        if (file is null) return Unavailable();
        if (file.ContentType is not ("image/jpeg" or "image/png" or "image/webp")
            || file.Length <= 0 || file.Length > RentalEvidenceLimits.MaximumFileSizeBytes)
        {
            await file.DisposeAsync();
            return Unavailable();
        }
        context.Response.Headers.ContentDisposition = "inline";
        context.Response.ContentLength = file.Length;
        return Results.Stream(async output =>
        {
            await using (file)
                await file.Content.CopyToAsync(output, context.RequestAborted);
        }, file.ContentType);
    }

    private static IResult Unavailable() => Results.Text(RentalPublicText.Get("ImageUnavailable"), statusCode: StatusCodes.Status404NotFound);
}

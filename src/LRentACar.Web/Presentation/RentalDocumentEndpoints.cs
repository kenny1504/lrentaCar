using System.Globalization;
using LRentACar.Core;

namespace LRentACar.Web.Presentation;

public static class RentalDocumentEndpoints
{
    public static IEndpointConventionBuilder MapRentalDocuments(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/admin/contrataciones/{rentalId:guid}/documento.pdf", DownloadAsync)
            .RequireAuthorization(policy => policy.RequireRole("Administrator"));

    private static async Task<IResult> DownloadAsync(Guid rentalId, HttpContext context,
        IRentalDocumentService documents, ILoggerFactory loggerFactory)
    {
        context.Response.Headers.CacheControl = "private, no-store";
        context.Response.Headers.Pragma = "no-cache";
        context.Response.Headers.XContentTypeOptions = "nosniff";
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow, noarchive";
        try
        {
            var data = await documents.GetDocumentAsync(rentalId, context.RequestAborted);
            if (data is null) return Results.NotFound();
            context.RequestAborted.ThrowIfCancellationRequested();
            var culture = CultureInfo.CurrentUICulture;
            var bytes = documents.GeneratePdf(data, culture);
            var number = string.Concat(data.Rental.Number.Where(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_'));
            var language = culture.TwoLetterISOLanguageName == "en" ? "en" : "es";
            return Results.File(bytes, "application/pdf", $"contratacion-{number}-{language}.pdf");
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            return Results.StatusCode(499);
        }
        catch (Exception exception)
        {
            loggerFactory.CreateLogger("RentalDocumentDownload").LogError("Unable to generate rental document {RentalId} ({ExceptionType}).", rentalId, exception.GetType().Name);
            return Results.Problem(detail: RentalDocumentText.Get("DownloadError"), statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}

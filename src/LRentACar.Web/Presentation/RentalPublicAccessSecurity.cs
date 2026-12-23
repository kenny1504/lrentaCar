using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace LRentACar.Web.Presentation;

public static class RentalPublicAccessSecurity
{
    public const string RateLimitPolicy = "rental-public";

    public static IServiceCollection AddRentalPublicAccessSecurity(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 30, Window = TimeSpan.FromMinutes(1), QueueLimit = 0,
                    AutoReplenishment = true
                }));
            options.OnRejected = async (context, cancellationToken) =>
            {
                if (!context.HttpContext.Request.Path.StartsWithSegments("/contratacion")) return;
                var response = context.HttpContext.Response;
                response.StatusCode = StatusCodes.Status429TooManyRequests;
                response.Headers.RetryAfter = "60";
                response.ContentType = "text/plain; charset=utf-8";
                // A body prevents status-code re-execution from replacing this rejection with the 404 page.
                await response.WriteAsync(RentalPublicText.Get("TooManyRequests"), cancellationToken);
            };
        });
        return services;
    }

    public static IApplicationBuilder UseRentalPublicAccessSecurity(this IApplicationBuilder app) =>
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/contratacion"))
            {
                // Registered before error/SEO middleware, so these restrictions also cover failures and rejections.
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers.CacheControl = "private, no-store, max-age=0";
                    context.Response.Headers.Pragma = "no-cache";
                    context.Response.Headers["Referrer-Policy"] = "no-referrer";
                    context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow, noarchive, nosnippet";
                    context.Response.Headers["X-Frame-Options"] = "DENY";
                    var imagePolicy = context.Response.Headers["Content-Security-Policy"].ToString();
                    context.Response.Headers["Content-Security-Policy"] =
                        (string.IsNullOrEmpty(imagePolicy) ? "" : imagePolicy + "; ")
                        + "frame-ancestors 'none'; base-uri 'self'; object-src 'none'; form-action 'self'";
                    context.Response.Headers.XContentTypeOptions = "nosniff";
                    return Task.CompletedTask;
                });
            }
            await next(context);
        });
}

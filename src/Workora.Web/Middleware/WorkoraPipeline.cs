using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;

namespace Workora.Web.Middleware;

public static class WorkoraPipeline
{
    public const string AuthRateLimit = "auth";

    public static IServiceCollection AddWorkoraWeb(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .SelectMany(entry => entry.Value!.Errors.Select(error =>
                        new ApiErrorField(
                            string.IsNullOrEmpty(entry.Key) ? null : entry.Key,
                            "INVALID_INPUT",
                            string.IsNullOrEmpty(error.ErrorMessage) ? "Invalid input." : error.ErrorMessage)))
                    .ToArray();

                return new BadRequestObjectResult(ApiResponses.ErrorBody(
                    StatusCodes.Status400BadRequest,
                    "VALIDATION_ERROR",
                    "Validation Failed",
                    "One or more validation errors occurred.",
                    errors));
            };
        });

        services.AddWorkoraAuthentication();
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(
                    ApiResponses.ErrorBody(
                        StatusCodes.Status429TooManyRequests,
                        "RATE_LIMITED",
                        "Too Many Requests",
                        "Too many requests. Please try again later."),
                    ct);
            };
            options.AddPolicy(AuthRateLimit, context => RateLimitPartition.GetSlidingWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new SlidingWindowRateLimiterOptions
                {
                    PermitLimit = 30,
                    Window = TimeSpan.FromMinutes(1),
                    SegmentsPerWindow = 6,
                    QueueLimit = 0
                }));
        });
        return services;
    }

    public static void UseWorkoraWeb(this WebApplication app)
    {
        app.UseExceptionHandler(exceptionApp =>
        {
            exceptionApp.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(ApiResponses.ErrorBody(
                    StatusCodes.Status500InternalServerError,
                    "INTERNAL_ERROR",
                    "Internal Server Error",
                    "An unexpected error occurred."));
            });
        });

        app.UseStatusCodePages(async statusContext =>
        {
            var response = statusContext.HttpContext.Response;
            if (response.HasStarted || response.ContentLength.HasValue || !string.IsNullOrEmpty(response.ContentType))
                return;

            var status = response.StatusCode;
            var phrase = ReasonPhrases.GetReasonPhrase(status);
            var code = status switch
            {
                StatusCodes.Status401Unauthorized => "UNAUTHORIZED",
                StatusCodes.Status403Forbidden => "FORBIDDEN",
                StatusCodes.Status404NotFound => "NOT_FOUND",
                _ => "HTTP_ERROR"
            };

            await response.WriteAsJsonAsync(ApiResponses.ErrorBody(status, code, phrase, phrase));
        });

        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
    }
}

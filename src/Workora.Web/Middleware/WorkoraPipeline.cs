using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Workora.Application.Common.Errors;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
using Workora.Web.Schemas.Common;

namespace Workora.Web.Middleware;

public static class WorkoraPipeline
{
    public const string AuthRateLimit = "auth";

    public static IServiceCollection AddWorkoraWeb(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = ValidationResponse.FromModelState);

        services.AddWorkoraAuthentication();
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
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
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            ExceptionHandler = ApiExceptionHandler.WriteAsync,
            AllowStatusCode404Response = true,
            SuppressDiagnosticsCallback = context => context.Exception is ModuleException
        });

        app.UseStatusCodePages(context =>
        {
            var response = context.HttpContext.Response;
            return response.WriteAsJsonAsync(ApiErrors.FromStatus(response.StatusCode), context.HttpContext.RequestAborted);
        });

        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
    }
}

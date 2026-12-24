using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Workora.Web.Middleware.Authentication;

namespace Workora.Web.Middleware;

public static class WorkoraPipeline
{
    public const string AuthRateLimit = "auth";

    public static IServiceCollection AddWorkoraWeb(this IServiceCollection services)
    {
        services.AddProblemDetails();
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
        app.UseExceptionHandler();
        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
    }
}

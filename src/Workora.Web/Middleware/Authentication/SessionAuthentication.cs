using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Workora.Domain.Enums;

namespace Workora.Web.Middleware.Authentication;

public static class SessionAuthentication
{
    public const string AdminOnly = "AdminOnly";

    internal static IServiceCollection AddWorkoraAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(SessionAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(
                SessionAuthenticationHandler.SchemeName, _ => { });

        services.AddAuthorizationBuilder()
            .AddPolicy(AdminOnly, policy => policy.RequireAuthenticatedUser().RequireRole(nameof(UserRole.Admin)));

        return services;
    }
}

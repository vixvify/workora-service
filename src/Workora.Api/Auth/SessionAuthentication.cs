using Microsoft.AspNetCore.Authentication;
using Workora.Domain.Enums;

namespace Workora.Api.Auth;

public static class SessionAuthentication
{
    public const string AdminOnly = "AdminOnly";

    public static IServiceCollection AddWorkoraAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(SessionAuthenticationHandler.SchemeName)
            .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(
                SessionAuthenticationHandler.SchemeName, _ => { });

        services.AddAuthorizationBuilder()
            .AddPolicy(AdminOnly, policy => policy.RequireAuthenticatedUser().RequireRole(nameof(UserRole.Admin)));

        return services;
    }
}

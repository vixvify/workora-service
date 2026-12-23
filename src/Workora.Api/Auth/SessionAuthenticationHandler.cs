using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Workora.Application.Services;
using Workora.Application.Validation;

namespace Workora.Api.Auth;

public sealed class SessionAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, AuthService service)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "WorkoraSession";
    public const string TokenName = "access_token";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authorization = Request.Headers.Authorization;
        if (authorization.Count == 0) return AuthenticateResult.NoResult();

        var token = PortalValueSchemas.ParseBearerToken(authorization);
        if (token is null) return AuthenticateResult.Fail("Invalid bearer credentials.");

        var session = await service.GetSessionAsync(token, Context.RequestAborted);
        if (session is null) return AuthenticateResult.Fail("Invalid or expired session.");

        var user = session.User;
        var identity = new ClaimsIdentity(
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, session.Role.ToString())
        ], Scheme.Name);
        var properties = new AuthenticationProperties();
        properties.StoreTokens([new() { Name = TokenName, Value = token }]);

        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), properties, Scheme.Name));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Bearer";
        return base.HandleChallengeAsync(properties);
    }
}

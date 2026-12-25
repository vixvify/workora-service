using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Validation;

namespace Workora.Web.Middleware.Authentication;

public static class BearerSession
{
    internal const string TokenName = "access_token";

    internal static string? ParseAuthorization(string? header) =>
        AuthenticationHeaderValue.TryParse(header, out var parsed)
        && string.Equals(parsed.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
        && AuthValueSchemas.IsToken(parsed.Parameter) ? parsed.Parameter : null;

    public static SessionUser GetSessionUser(this ClaimsPrincipal user) => new(
        Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!),
        user.Identity!.Name!,
        user.FindFirstValue(ClaimTypes.Email)!,
        user.FindFirstValue(ClaimTypes.Role)!);

    public static Task<string?> GetSessionTokenAsync(this HttpContext context) =>
        context.GetTokenAsync(TokenName);
}

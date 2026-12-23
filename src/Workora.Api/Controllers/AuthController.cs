using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Workora.Api.Auth;
using Workora.Application.Auth;
using Workora.Application.Services;
using Workora.Application.Validation;

namespace Workora.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(16384)]
public sealed class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct) =>
        await service.RegisterAsync(request.Name, request.Email, request.Password, ct) ? StatusCode(201) : Conflict();

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<SessionResponse>> Login(LoginRequest request, CancellationToken ct) =>
        await service.LoginAsync(request.Email, request.Password, ct) is { } session ? Ok(session) : Unauthorized();

    [HttpGet("session")]
    [Authorize]
    public SessionUser GetSession() => new(
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
        User.Identity!.Name!,
        User.FindFirstValue(ClaimTypes.Email)!);

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = await HttpContext.GetTokenAsync(SessionAuthenticationHandler.TokenName);
        if (token is null) return Challenge();

        await service.LogoutAsync(token, ct);
        return NoContent();
    }

    [HttpPost("google/start")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<GoogleAuthorization>> StartGoogle(GoogleStartRequest request, CancellationToken ct)
    {
        var result = await service.StartGoogleAsync(request.RedirectUri, ct);
        return result.Authorization is { } authorization ? Ok(authorization) : GoogleError(result.Error);
    }

    [HttpPost("google/callback")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<SessionResponse>> GoogleCallback(GoogleCallbackRequest request, CancellationToken ct)
    {
        var result = await service.CompleteGoogleAsync(new(request.Code, request.State, request.Transaction, request.RedirectUri), ct);
        return result.Session is { } session ? Ok(session) : GoogleError(result.Error);
    }

    private ObjectResult GoogleError(GoogleAuthError error) => error switch
    {
        GoogleAuthError.Unavailable => Problem(statusCode: 503, title: "Google sign-in is not configured."),
        GoogleAuthError.Conflict => Problem(statusCode: 409, title: "An account already exists for this email."),
        _ => Problem(statusCode: 400, title: "The Google authorization could not be completed.")
    };
}

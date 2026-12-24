using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Workora.Web.Middleware;
using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Services;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Schemas.Auth;

namespace Workora.Api.Controllers.Auth;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(16384)]
public sealed class AuthController(AuthService service, SessionService sessions) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting(WorkoraPipeline.AuthRateLimit)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct) =>
        await service.RegisterAsync(request.Name, request.Email, request.Password, ct) ? StatusCode(201) : Conflict();

    [HttpPost("login")]
    [EnableRateLimiting(WorkoraPipeline.AuthRateLimit)]
    public async Task<ActionResult<SessionResponse>> Login(LoginRequest request, CancellationToken ct) =>
        await service.LoginAsync(request.Email, request.Password, ct) is { } session ? Ok(session) : Unauthorized();

    [HttpGet("session")]
    [Authorize]
    public SessionUser GetSession() => User.GetSessionUser();

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = await HttpContext.GetSessionTokenAsync();
        if (token is null) return Challenge();

        await sessions.LogoutAsync(token, ct);
        return NoContent();
    }
}

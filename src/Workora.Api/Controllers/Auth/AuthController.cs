using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Services;
using Workora.Web.Middleware;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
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
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        await service.RegisterAsync(request.Name, request.Email, request.Password, ct);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponses.Success<object?>(null, StatusCodes.Status201Created, "CREATED", "Account created."));
    }

    [HttpPost("login")]
    [EnableRateLimiting(WorkoraPipeline.AuthRateLimit)]
    public async Task<ActionResult<ApiSuccessResponse<SessionResponse>>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.LoginAsync(request.Email, request.Password, ct)));

    [HttpGet("session")]
    [Authorize]
    public ActionResult<ApiSuccessResponse<SessionUser>> GetSession() =>
        Ok(ApiResponses.Success(User.GetSessionUser()));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = await HttpContext.GetSessionTokenAsync();
        if (token is null) return Challenge();

        await sessions.LogoutAsync(token, ct);
        return Ok(ApiResponses.Success<object?>(null, message: "Signed out."));
    }
}

using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Workora.Application.Auth;
using Workora.Application.Services;

namespace Workora.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(16384)]
public sealed class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var email = request.Email.Trim();
        var passwordLength = request.Password.EnumerateRunes().Count();
        if (name.Length is < 2 or > 100 || !AuthService.IsEmail(email) || passwordLength is < 15 or > 128)
            return BadRequest();

        return await service.RegisterAsync(name, email, request.Password, ct) ? StatusCode(201) : Conflict();
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<SessionResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        if (!AuthService.IsEmail(request.Email.Trim())) return BadRequest();
        return await service.LoginAsync(request.Email, request.Password, ct) is { } session ? Ok(session) : Unauthorized();
    }

    [HttpGet("session")]
    public async Task<ActionResult<SessionUser>> GetSession(CancellationToken ct)
    {
        var token = ReadBearerToken();
        return token is not null && await service.GetSessionAsync(token, ct) is { } user ? Ok(user) : Unauthorized();
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var token = ReadBearerToken();
        if (token is null) return Unauthorized();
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
        if (!IsToken(request.State) || !IsToken(request.Transaction)) return BadRequest();
        var result = await service.CompleteGoogleAsync(new(request.Code, request.State, request.Transaction, request.RedirectUri), ct);
        return result.Session is { } session ? Ok(session) : GoogleError(result.Error);
    }

    private ObjectResult GoogleError(GoogleAuthError error) => error switch
    {
        GoogleAuthError.Unavailable => Problem(statusCode: 503, title: "Google sign-in is not configured."),
        GoogleAuthError.Conflict => Problem(statusCode: 409, title: "An account already exists for this email."),
        _ => Problem(statusCode: 400, title: "The Google authorization could not be completed.")
    };

    private string? ReadBearerToken() =>
        AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
        && string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
        && header.Parameter is { } token && IsToken(token) ? token : null;

    private static bool IsToken(string value) => value.Length is >= 32 and <= 2048
        && value.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_' or '.' or '~');

    public sealed record RegisterRequest([Required, StringLength(100)] string Name,
        [Required, StringLength(254)] string Email, [Required, StringLength(256)] string Password);
    public sealed record LoginRequest([Required, StringLength(254)] string Email,
        [Required, StringLength(256)] string Password);
    public sealed record GoogleStartRequest([Required, StringLength(2048)] string RedirectUri);
    public sealed record GoogleCallbackRequest([Required, StringLength(4096)] string Code,
        [Required, StringLength(2048)] string State, [Required, StringLength(2048)] string Transaction,
        [Required, StringLength(2048)] string RedirectUri);
}

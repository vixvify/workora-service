using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Workora.Application.Auth.Contracts;
using Workora.Application.Auth.Services;
using Workora.Web.Middleware;
using Workora.Web.Responses;
using Workora.Web.Schemas.Auth;

namespace Workora.Api.Controllers.Auth;

[ApiController]
[Route("api/auth/google")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(16384)]
[EnableRateLimiting(WorkoraPipeline.AuthRateLimit)]
public sealed class GoogleAuthController(GoogleAuthService service) : ControllerBase
{
    [HttpPost("start")]
    public async Task<ActionResult<ApiSuccessResponse<GoogleAuthorization>>> Start(GoogleStartRequest request, CancellationToken ct)
    {
        var result = await service.StartGoogleAsync(request.RedirectUri, ct);
        return result.Authorization is { } authorization
            ? Ok(ApiResponses.Success(authorization))
            : GoogleError(result.Error);
    }

    [HttpPost("callback")]
    public async Task<ActionResult<ApiSuccessResponse<SessionResponse>>> Callback(GoogleCallbackRequest request, CancellationToken ct)
    {
        var result = await service.CompleteGoogleAsync(new(request.Code, request.State, request.Transaction, request.RedirectUri), ct);
        return result.Session is { } session
            ? Ok(ApiResponses.Success(session))
            : GoogleError(result.Error);
    }

    private ObjectResult GoogleError(GoogleAuthError error) => error switch
    {
        GoogleAuthError.Unavailable => ApiResponses.Error(
            StatusCodes.Status503ServiceUnavailable,
            "GOOGLE_UNAVAILABLE",
            "Service Unavailable",
            "Google sign-in is not configured."),
        GoogleAuthError.Conflict => ApiResponses.Error(
            StatusCodes.Status409Conflict,
            "EMAIL_ALREADY_EXISTS",
            "Conflict",
            "An account already exists for this email."),
        _ => ApiResponses.Error(
            StatusCodes.Status400BadRequest,
            "GOOGLE_AUTH_FAILED",
            "Bad Request",
            "The Google authorization could not be completed.")
    };
}

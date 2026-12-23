using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Workora.Application.Auth;
using Workora.Application.Services;
using Workora.Web.Middleware;
using Workora.Web.Schemas;

namespace Workora.Api.Controllers;

[ApiController]
[Route("api/auth/google")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(16384)]
[EnableRateLimiting(WorkoraPipeline.AuthRateLimit)]
public sealed class GoogleAuthController(GoogleAuthService service) : ControllerBase
{
    [HttpPost("start")]
    public async Task<ActionResult<GoogleAuthorization>> Start(GoogleStartRequest request, CancellationToken ct)
    {
        var result = await service.StartGoogleAsync(request.RedirectUri, ct);
        return result.Authorization is { } authorization ? Ok(authorization) : GoogleError(result.Error);
    }

    [HttpPost("callback")]
    public async Task<ActionResult<SessionResponse>> Callback(GoogleCallbackRequest request, CancellationToken ct)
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

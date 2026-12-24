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
    public async Task<ActionResult<ApiSuccessResponse<GoogleAuthorization>>> Start(GoogleStartRequest request, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.StartGoogleAsync(request.RedirectUri, ct)));

    [HttpPost("callback")]
    public async Task<ActionResult<ApiSuccessResponse<SessionResponse>>> Callback(GoogleCallbackRequest request, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.CompleteGoogleAsync(
            new(request.Code, request.State, request.Transaction, request.RedirectUri), ct)));
}

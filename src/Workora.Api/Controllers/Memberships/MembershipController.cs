using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Memberships.Contracts;
using Workora.Application.Memberships.Services;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;

namespace Workora.Api.Controllers.Memberships;

[ApiController]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/membership")]
public sealed class MembershipController(MembershipService service) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<ApiSuccessResponse<MembershipAccount>>> Get(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetAsync(User.GetSessionUser().Id, ct)));

    [HttpPost("enroll")]
    public async Task<ActionResult<ApiSuccessResponse<MembershipResponse>>> Enroll(EnrollRequest request, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.EnrollAsync(User.GetSessionUser().Id, request, ct)));
}

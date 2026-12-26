using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Services;
using Workora.Application.Common.Contracts;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
using Workora.Web.Schemas.Common;

namespace Workora.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = SessionAuthentication.AdminOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/admin/memberships")]
public sealed class AdminMembershipsController(AdminMembershipService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<PaginatedResponse<AdminMembership>>>> Get(
        [FromQuery] PaginationQuery page, [FromQuery] string? search, [FromQuery] bool expired, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.ListAsync(new(page.Page, page.PageSize, search, expired), ct)));
}

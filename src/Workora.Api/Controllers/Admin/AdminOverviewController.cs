using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Services;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;

namespace Workora.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = SessionAuthentication.AdminOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/admin/overview")]
public sealed class AdminOverviewController(AdminOverviewService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<AdminOverview>>> Get(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetAsync(ct)));
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Content.Contracts;
using Workora.Application.Content.Services;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;

namespace Workora.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = SessionAuthentication.AdminOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/admin/content")]
public sealed class AdminContentController(ContentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<PortalContent>>> Get(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetAsync(ct)));

    [HttpPost]
    [RequestSizeLimit(1_000_000)]
    public async Task<ActionResult<ApiSuccessResponse<PortalContent>>> Publish(PortalContent input, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.PublishAsync(input, ct)));
}

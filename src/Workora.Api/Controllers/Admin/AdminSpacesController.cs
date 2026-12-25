using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Services;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
using Workora.Web.Schemas.Admin;

namespace Workora.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = SessionAuthentication.AdminOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/admin/spaces")]
public sealed class AdminSpacesController(AdminCatalogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<AdminSpace[]>>> List([FromQuery] Guid? branch, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.ListSpacesAsync(branch, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiSuccessResponse<AdminSpace>>> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetSpaceAsync(id, ct)));

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(AdminFormRequest.RequestLimit)]
    public async Task<ActionResult<ApiSuccessResponse<AdminSpace>>> Create([FromForm] AdminFormRequest form, CancellationToken ct)
    {
        var space = await service.SaveSpaceAsync(null, form.Parse<SpaceInput>(), await form.ReadImageAsync(ct), form.Image?.ContentType, ct);
        return CreatedAtAction(nameof(Get), new { id = space.Id }, ApiResponses.Success(space, 201, "CREATED"));
    }

    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(AdminFormRequest.RequestLimit)]
    public async Task<ActionResult<ApiSuccessResponse<AdminSpace>>> Update(Guid id, [FromForm] AdminFormRequest form, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.SaveSpaceAsync(id, form.Parse<SpaceInput>(), await form.ReadImageAsync(ct), form.Image?.ContentType, ct)));
}

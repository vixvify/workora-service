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
[Route("api/admin/branches")]
public sealed class AdminBranchesController(AdminCatalogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<AdminBranch[]>>> List(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.ListBranchesAsync(ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiSuccessResponse<AdminBranch>>> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetBranchAsync(id, ct)));

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(AdminFormRequest.RequestLimit)]
    public async Task<ActionResult<ApiSuccessResponse<AdminBranch>>> Create([FromForm] AdminFormRequest form, CancellationToken ct)
    {
        var branch = await service.SaveBranchAsync(null, form.Parse<BranchInput>(), await form.ReadImageAsync(ct), form.Image?.ContentType, ct);
        return CreatedAtAction(nameof(Get), new { id = branch.Id }, ApiResponses.Success(branch, 201, "CREATED"));
    }

    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(AdminFormRequest.RequestLimit)]
    public async Task<ActionResult<ApiSuccessResponse<AdminBranch>>> Update(Guid id, [FromForm] AdminFormRequest form, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.SaveBranchAsync(id, form.Parse<BranchInput>(), await form.ReadImageAsync(ct), form.Image?.ContentType, ct)));
}

using Microsoft.AspNetCore.Mvc;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Services;
using Workora.Web.Responses;

namespace Workora.Api.Controllers.Catalog;

[ApiController]
[Route("api/branches")]
public sealed class BranchesController(PortalCatalogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<BranchResponse[]>>> Get(CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.GetBranchesAsync(ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiSuccessResponse<BranchResponse>>> Get(Guid id, CancellationToken ct) =>
        await service.GetBranchAsync(id, ct) is { } branch
            ? Ok(ApiResponses.Success(branch))
            : ApiResponses.NotFound("Branch was not found.", "BRANCH_NOT_FOUND");
}

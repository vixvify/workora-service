using Microsoft.AspNetCore.Mvc;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Services;

namespace Workora.Api.Controllers.Catalog;

[ApiController]
[Route("api/branches")]
public sealed class BranchesController(PortalCatalogService service) : ControllerBase
{
    [HttpGet]
    public Task<BranchResponse[]> Get(CancellationToken ct) => service.GetBranchesAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BranchResponse>> Get(Guid id, CancellationToken ct) =>
        await service.GetBranchAsync(id, ct) is { } branch ? Ok(branch) : NotFound();
}

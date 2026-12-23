using Microsoft.AspNetCore.Mvc;
using Workora.Application.Portal;
using Workora.Application.Services;
using Workora.Application.Validation;

namespace Workora.Api.Controllers;

[ApiController]
[Route("api/spaces")]
public sealed class SpacesController(PortalCatalogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SpaceResponse[]>> Get([FromQuery] SpaceSearchRequest request, CancellationToken ct) =>
        Ok(request.ToSearch() is { } search ? await service.GetSpacesAsync(search, ct) : Array.Empty<SpaceResponse>());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpaceResponse>> Get(Guid id, CancellationToken ct) =>
        await service.GetSpaceAsync(id, ct) is { } space ? Ok(space) : NotFound();

    [HttpGet("{id:guid}/availability")]
    public async Task<ActionResult<AvailabilitySlot[]>> GetAvailability(Guid id, [FromQuery] AvailabilityRequest request,
        CancellationToken ct) =>
        await service.GetAvailabilityAsync(id, request.Date!.Value, ct) is { } slots ? Ok(slots) : NotFound();
}

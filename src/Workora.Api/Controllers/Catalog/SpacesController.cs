using Microsoft.AspNetCore.Mvc;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Services;
using Workora.Web.Responses;
using Workora.Web.Schemas.Catalog;

namespace Workora.Api.Controllers.Catalog;

[ApiController]
[Route("api/spaces")]
public sealed class SpacesController(PortalCatalogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<SpaceResponse[]>>> Get([FromQuery] SpaceSearchRequest request, CancellationToken ct) =>
        Ok(ApiResponses.Success(
            request.ToSearch() is { } search ? await service.GetSpacesAsync(search, ct) : Array.Empty<SpaceResponse>()));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiSuccessResponse<SpaceResponse>>> Get(Guid id, CancellationToken ct) =>
        await service.GetSpaceAsync(id, ct) is { } space
            ? Ok(ApiResponses.Success(space))
            : ApiResponses.NotFound("Space was not found.", "SPACE_NOT_FOUND");

    [HttpGet("{id:guid}/availability")]
    public async Task<ActionResult<ApiSuccessResponse<AvailabilitySlot[]>>> GetAvailability(Guid id, [FromQuery] AvailabilityRequest request,
        CancellationToken ct) =>
        await service.GetAvailabilityAsync(id, request.Date!.Value, ct) is { } slots
            ? Ok(ApiResponses.Success(slots))
            : ApiResponses.NotFound("Space was not found.", "SPACE_NOT_FOUND");
}

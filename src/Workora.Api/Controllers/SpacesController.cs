using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Portal;
using Workora.Application.Services;
using Workora.Domain.Enums;

namespace Workora.Api.Controllers;

[ApiController]
[Route("api/spaces")]
public sealed class SpacesController(PortalCatalogService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SpaceResponse[]>> Get([FromQuery] string? branch, [FromQuery] string? type,
        [FromQuery] DateOnly? date, [FromQuery, Range(0, 23)] int? time,
        [FromQuery, Range(1, 1000)] int? people, [FromQuery, Range(0, 1000000)] int? maxPrice, CancellationToken ct)
    {
        Guid? branchId = null;
        if (branch is not null)
        {
            if (!Guid.TryParse(branch, out var parsed)) return Ok(Array.Empty<SpaceResponse>());
            branchId = parsed;
        }

        SpaceType? spaceType = type switch
        {
            "desk" => SpaceType.HotDesk,
            "meeting" => SpaceType.MeetingRoom,
            "office" => SpaceType.PrivateOffice,
            _ => null
        };
        if (type is not null && spaceType is null) return BadRequest();
        if (date == DateOnly.MaxValue) return BadRequest();

        return Ok(await service.GetSpacesAsync(new(branchId, spaceType, date, time, people, maxPrice), ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpaceResponse>> Get(Guid id, CancellationToken ct) =>
        await service.GetSpaceAsync(id, ct) is { } space ? Ok(space) : NotFound();

    [HttpGet("{id:guid}/availability")]
    public async Task<ActionResult<AvailabilitySlot[]>> GetAvailability(Guid id,
        [FromQuery, Required] DateOnly? date, CancellationToken ct)
    {
        if (date is null || date == DateOnly.MaxValue) return BadRequest();

        return await service.GetAvailabilityAsync(id, date.Value, ct) is { } slots ? Ok(slots) : NotFound();
    }
}

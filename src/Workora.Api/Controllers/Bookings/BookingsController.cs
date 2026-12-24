using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Services;
using Workora.Application.Common.Contracts;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
using Workora.Web.Schemas.Bookings;
using Workora.Web.Schemas.Common;

namespace Workora.Api.Controllers.Bookings;

[ApiController]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/bookings")]
public sealed class BookingsController(BookingService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<PaginatedResponse<BookingResponse>>>> Get(
        [FromQuery] PaginationQuery query, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.ListAsync(User.GetSessionUser().Id, query.Page, query.PageSize, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiSuccessResponse<BookingResponse>>> GetById(Guid id, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.FindAsync(User.GetSessionUser().Id, id, ct)));

    [HttpPost]
    public async Task<ActionResult<ApiSuccessResponse<BookingResponse>>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var booking = await service.CreateAsync(User.GetSessionUser().Id,
            new(request.SpaceId!.Value, request.Date!.Value, request.StartHour!.Value, request.DurationHours), ct);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id },
            ApiResponses.Success(booking, StatusCodes.Status201Created, "CREATED", "Booking created."));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<ApiSuccessResponse<BookingResponse>>> Cancel(Guid id, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.CancelAsync(User.GetSessionUser().Id, id, ct),
            message: "Booking cancelled."));
}

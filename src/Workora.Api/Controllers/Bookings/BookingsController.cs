using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Services;
using Workora.Application.Common.Contracts;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
using Workora.Web.Schemas.Bookings;

namespace Workora.Api.Controllers.Bookings;

[ApiController]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/bookings")]
public sealed class BookingsController(BookingService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<PaginatedResponse<BookingResponse>>>> Get(
        [FromQuery] BookingHistoryQuery query,
        CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.ListAsync(User.GetSessionUser().Id, query.Page, query.PageSize, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiSuccessResponse<BookingResponse>>> GetById(Guid id, CancellationToken ct) =>
        await service.FindAsync(User.GetSessionUser().Id, id, ct) is { } booking
            ? Ok(ApiResponses.Success(booking))
            : ApiResponses.NotFound("Booking was not found.", "BOOKING_NOT_FOUND");

    [HttpPost]
    public async Task<ActionResult<ApiSuccessResponse<BookingResponse>>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(User.GetSessionUser().Id,
            new(request.SpaceId!.Value, request.Date!.Value, request.StartHour!.Value, request.DurationHours), ct);
        return result.Booking is { } booking
            ? CreatedAtAction(
                nameof(GetById),
                new { id = booking.Id },
                ApiResponses.Success(booking, StatusCodes.Status201Created, "CREATED", "Booking created."))
            : ToError(result.Error);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<ApiSuccessResponse<BookingResponse>>> Cancel(Guid id, CancellationToken ct)
    {
        var result = await service.CancelAsync(User.GetSessionUser().Id, id, ct);
        return result.Booking is { } booking
            ? Ok(ApiResponses.Success(booking, message: "Booking cancelled."))
            : ToError(result.Error);
    }

    private ObjectResult ToError(BookingError error) => error switch
    {
        BookingError.NotFound => ApiResponses.NotFound("Booking or space was not found.", "BOOKING_NOT_FOUND"),
        BookingError.SlotUnavailable => ApiResponses.Error(
            StatusCodes.Status409Conflict,
            "SLOT_UNAVAILABLE",
            "Conflict",
            "The selected time is no longer available."),
        BookingError.CannotCancel => ApiResponses.Error(
            StatusCodes.Status409Conflict,
            "CANNOT_CANCEL",
            "Conflict",
            "This booking can no longer be cancelled."),
        _ => ApiResponses.Error(
            StatusCodes.Status400BadRequest,
            "INVALID_BOOKING_TIME",
            "Bad Request",
            "The selected time is outside the available booking hours.")
    };
}

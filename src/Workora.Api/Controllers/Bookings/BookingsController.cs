using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Web.Middleware;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Services;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Schemas.Bookings;

namespace Workora.Api.Controllers.Bookings;

[ApiController]
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/bookings")]
public sealed class BookingsController(BookingService service) : ControllerBase
{
    [HttpGet]
    public Task<BookingResponse[]> Get([FromQuery] BookingHistoryQuery query, CancellationToken ct) =>
        service.ListAsync(User.GetSessionUser().Id, query.Offset, query.Limit, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken ct) =>
        await service.FindAsync(User.GetSessionUser().Id, id, ct) is { } booking ? Ok(booking) : NotFound();

    [HttpPost]
    public async Task<ActionResult<BookingResponse>> Create(CreateBookingRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(User.GetSessionUser().Id,
            new(request.SpaceId!.Value, request.Date!.Value, request.StartHour!.Value, request.DurationHours), ct);
        return result.Booking is { } booking
            ? CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking)
            : ToError(result.Error);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<BookingResponse>> Cancel(Guid id, CancellationToken ct)
    {
        var result = await service.CancelAsync(User.GetSessionUser().Id, id, ct);
        return result.Booking is { } booking ? Ok(booking) : ToError(result.Error);
    }

    private ObjectResult ToError(BookingError error) => error switch
    {
        BookingError.NotFound => Problem(statusCode: 404, title: "Booking or space was not found."),
        BookingError.SlotUnavailable => Problem(statusCode: 409, title: "The selected time is no longer available."),
        BookingError.CannotCancel => Problem(statusCode: 409, title: "This booking can no longer be cancelled."),
        _ => Problem(statusCode: 400, title: "The selected time is outside the available booking hours.")
    };
}

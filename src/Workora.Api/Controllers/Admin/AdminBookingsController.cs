using Workora.Application.Bookings.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Services;
using Workora.Application.Common.Contracts;
using Workora.Web.Middleware.Authentication;
using Workora.Web.Responses;
using Workora.Web.Schemas.Common;

namespace Workora.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = SessionAuthentication.AdminOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/admin/bookings")]
public sealed class AdminBookingsController(AdminBookingService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiSuccessResponse<PaginatedResponse<AdminBooking>>>> List(
        [FromQuery] PaginationQuery page, [FromQuery] Guid? branch, [FromQuery] DateOnly? date,
        [FromQuery] BookingFilter filter, [FromQuery] string? search, CancellationToken ct) =>
        Ok(ApiResponses.Success(await service.ListAsync(new(branch, date, page.Page, page.PageSize, filter, search), ct)));
}

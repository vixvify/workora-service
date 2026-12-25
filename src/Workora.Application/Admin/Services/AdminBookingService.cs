using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Errors;
using Workora.Application.Admin.Factories;
using Workora.Application.Admin.Repositories;
using Workora.Application.Common.Contracts;
using Workora.Application.Common.Pagination;
using Workora.Application.Common.Time;
using Workora.Application.Common.Validation;

namespace Workora.Application.Admin.Services;

public sealed class AdminBookingService(IAdminRepository repository, TimeProvider clock)
{
    public async Task<PaginatedResponse<AdminBooking>> ListAsync(AdminBookingQuery query, CancellationToken ct)
    {
        if (!Pagination.IsValidRequest(query.Page, query.PageSize)
            || (query.Date is { } date && (!ReservationTimeSchema.IsDate(date) || date == DateOnly.MinValue)))
            throw AdminErrors.InvalidInput("Enter a valid booking date and page.");

        var (from, until) = query.Date is { } day ? BangkokTime.DayBounds(day) : ((DateTime?, DateTime?))(null, null);
        var page = await repository.ListBookingsAsync(query, from, until, ct);
        var now = clock.GetUtcNow().UtcDateTime;
        return new(page.Items.Select(booking => AdminResponseFactory.FromBooking(booking, now)).ToArray(), page.Pagination);
    }
}

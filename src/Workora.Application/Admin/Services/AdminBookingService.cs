using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Validation;
using Workora.Application.Admin.Factories;
using Workora.Application.Admin.Repositories;
using Workora.Application.Common.Contracts;
using Workora.Application.Common.Time;

namespace Workora.Application.Admin.Services;

public sealed class AdminBookingService(IAdminRepository repository, TimeProvider clock)
{
    public async Task<PaginatedResponse<AdminBooking>> ListAsync(AdminBookingQuery query, CancellationToken ct)
    {
        AdminBookingSchema.Validate(query);
        var (from, until) = query.Date is { } day ? BangkokTime.DayBounds(day) : ((DateTime?, DateTime?))(null, null);
        var now = clock.GetUtcNow().UtcDateTime;
        var page = await repository.ListBookingsAsync(query, from, until, now, ct);
        return new(page.Items.Select(booking => AdminResponseFactory.FromBooking(booking, now)).ToArray(), page.Pagination);
    }
}

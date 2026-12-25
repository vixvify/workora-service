using Workora.Domain.Entities;
using Workora.Application.Common.Contracts;
using Workora.Application.Bookings.Contracts;

namespace Workora.Application.Bookings.Repositories;

public interface IBookingRepository
{
    Task<PaginatedResponse<BookingSnapshot>> ListAsync(Guid userId, int page, int pageSize, CancellationToken ct);
    Task<BookingSnapshot?> FindAsync(Guid userId, Guid id, CancellationToken ct);
    Task AddAsync(Booking booking, DateTime spaceRevision, DateTime branchRevision, DateTime now, CancellationToken ct);
    Task CancelAsync(Guid userId, Guid id, DateTime now, CancellationToken ct);
}

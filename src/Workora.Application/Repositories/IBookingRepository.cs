using Workora.Application.Bookings;
using Workora.Domain.Entities;

namespace Workora.Application.Repositories;

public interface IBookingRepository
{
    Task<BookingSnapshot[]> ListAsync(Guid userId, int offset, int limit, CancellationToken ct);
    Task<BookingSnapshot?> FindAsync(Guid userId, Guid id, CancellationToken ct);
    Task<bool> TryAddAsync(Booking booking, DateTime now, CancellationToken ct);
    Task CancelAsync(Guid userId, Guid id, DateTime now, CancellationToken ct);
}

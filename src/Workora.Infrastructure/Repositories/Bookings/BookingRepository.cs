using Microsoft.EntityFrameworkCore;
using Workora.Application.Common.Contracts;
using Workora.Application.Common.Pagination;
using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Infrastructure.Data;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Repositories;

namespace Workora.Infrastructure.Repositories.Bookings;

internal sealed class BookingRepository(ApplicationDbContext db) : IBookingRepository
{
    public async Task<PaginatedResponse<BookingSnapshot>> ListAsync(Guid userId, int page, int pageSize, BookingFilter filter, DateTime now, CancellationToken ct)
    {
        var query = db.Bookings.AsNoTracking().Where(booking => booking.UserId == userId).FilterBy(filter, now);
        var (offset, pagination) = Pagination.Resolve(page, pageSize, await query.CountAsync(ct));
        var ordered = filter == BookingFilter.All
            ? query.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id)
            : query.SortByTime(filter);
        var items = await Project(ordered
                .Skip(offset)
                .Take(pagination.PageSize))
            .ToArrayAsync(ct);
        return new(items, pagination);
    }

    public Task<BookingSnapshot?> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        Project(db.Bookings.AsNoTracking().Where(booking => booking.UserId == userId && booking.Id == id))
            .SingleOrDefaultAsync(ct);

    public async Task AddAsync(Booking booking, int? usageVersion, DateTime spaceRevision, DateTime branchRevision, DateTime now, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT id FROM spaces WHERE id = {booking.SpaceId} FOR NO KEY UPDATE", ct);
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT id FROM branches WHERE id = (SELECT branch_id FROM spaces WHERE id = {booking.SpaceId}) FOR SHARE", ct);

        // Keep the quoted rate and opening hours consistent with concurrent admin updates.
        var current = await db.Spaces.AnyAsync(space => space.Id == booking.SpaceId
            && space.UpdatedAt == spaceRevision && space.Branch.UpdatedAt == branchRevision, ct);
        if (!current) throw new DbUpdateConcurrencyException();

        await db.Bookings.Where(existing => existing.SpaceId == booking.SpaceId
            && existing.StartAt < booking.EndAt && existing.EndAt > booking.StartAt
            && existing.Status == BookingStatus.PendingPayment && existing.ExpiresAt <= now)
            .ExecuteUpdateAsync(set => set.SetProperty(existing => existing.Status, BookingStatus.Expired)
                .SetProperty(existing => existing.UpdatedAt, now), ct);

        // A competing booking may have consumed the same allowance since pricing.
        if (booking.MembershipId is { } id)
        {
            var updated = await db.Memberships.Where(m => m.Id == id && m.UserId == booking.UserId
                    && m.UsageVersion == usageVersion)
                .ExecuteUpdateAsync(set => set.SetProperty(m => m.UsageVersion, m => m.UsageVersion + 1)
                    .SetProperty(m => m.UpdatedAt, now), ct);
            if (updated == 0) throw new DbUpdateConcurrencyException();
        }

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    public Task CancelAsync(Guid userId, Guid id, DateTime now, CancellationToken ct) =>
        db.Bookings.Where(booking => booking.UserId == userId && booking.Id == id && booking.StartAt > now
            && (booking.Status == BookingStatus.Confirmed
                || (booking.Status == BookingStatus.PendingPayment && booking.ExpiresAt > now)))
            .ExecuteUpdateAsync(set => set.SetProperty(booking => booking.Status, BookingStatus.Cancelled)
                .SetProperty(booking => booking.CancelledAt, now)
                .SetProperty(booking => booking.UpdatedAt, now), ct);

    private static IQueryable<BookingSnapshot> Project(IQueryable<Booking> bookings) =>
        from booking in bookings
        let payment = booking.Payments.OrderByDescending(payment => payment.Status == PaymentStatus.Success)
            .ThenByDescending(payment => payment.CreatedAt).ThenByDescending(payment => payment.Id).FirstOrDefault()
        select new BookingSnapshot(booking.Id, booking.BookingNumber, booking.SpaceId, booking.Space.Name,
            booking.Space.Branch.Name, booking.StartAt, booking.EndAt, booking.TotalAmount, booking.Status,
            booking.ExpiresAt, booking.CancelledAt, payment == null ? null : payment.Method,
            payment == null ? null : payment.Status, booking.MemberDiscount);
}

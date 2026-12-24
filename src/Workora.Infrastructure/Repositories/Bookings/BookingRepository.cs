using Microsoft.EntityFrameworkCore;
using Npgsql;
using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Infrastructure.Data;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Repositories;

namespace Workora.Infrastructure.Repositories.Bookings;

internal sealed class BookingRepository(ApplicationDbContext db) : IBookingRepository
{
    public async Task<(BookingSnapshot[] Items, int TotalItems)> ListAsync(Guid userId, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Bookings.AsNoTracking().Where(booking => booking.UserId == userId);
        var totalItems = await query.CountAsync(ct);
        var items = await Project(query
                .OrderByDescending(booking => booking.CreatedAt)
                .ThenByDescending(booking => booking.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize))
            .ToArrayAsync(ct);
        return (items, totalItems);
    }

    public Task<BookingSnapshot?> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        Project(db.Bookings.AsNoTracking().Where(booking => booking.UserId == userId && booking.Id == id))
            .SingleOrDefaultAsync(ct);

    public async Task<bool> TryAddAsync(Booking booking, DateTime now, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        await db.Bookings.Where(existing => existing.SpaceId == booking.SpaceId
            && existing.StartAt < booking.EndAt && existing.EndAt > booking.StartAt
            && existing.Status == BookingStatus.PendingPayment && existing.ExpiresAt <= now)
            .ExecuteUpdateAsync(set => set.SetProperty(existing => existing.Status, BookingStatus.Expired)
                .SetProperty(existing => existing.UpdatedAt, now), ct);

        db.Bookings.Add(booking);
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ExclusionViolation,
            ConstraintName: "exclude_overlapping_bookings"
        })
        {
            return false;
        }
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
            payment == null ? null : payment.Status);
}

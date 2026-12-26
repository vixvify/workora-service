using Workora.Application.Bookings.Contracts;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Infrastructure.Repositories.Bookings;

internal static class BookingFilterQuery
{
    internal static IQueryable<Booking> FilterBy(this IQueryable<Booking> query, BookingFilter filter, DateTime now) =>
        filter switch
        {
            BookingFilter.Upcoming => query.Where(b => b.EndAt > now && (b.Status == BookingStatus.Confirmed
                || b.Status == BookingStatus.PendingPayment && b.ExpiresAt > now)),
            BookingFilter.Completed => query.Where(b => b.Status == BookingStatus.Completed
                || b.Status == BookingStatus.Confirmed && b.EndAt <= now),
            BookingFilter.Expired => query.Where(b => b.Status == BookingStatus.Expired
                || b.Status == BookingStatus.PendingPayment && b.ExpiresAt <= now),
            BookingFilter.Cancelled => query.Where(b => b.Status == BookingStatus.Cancelled),
            _ => query
        };

    internal static IOrderedQueryable<Booking> SortByTime(this IQueryable<Booking> query, BookingFilter filter) =>
        filter == BookingFilter.Upcoming ? query.OrderBy(b => b.StartAt).ThenBy(b => b.Id)
            : query.OrderByDescending(b => b.StartAt).ThenByDescending(b => b.Id);
}

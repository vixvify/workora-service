using Workora.Application.Common.Contracts;
using Workora.Domain.Entities;
using Workora.Application.Bookings.Contracts;

namespace Workora.Application.Bookings.Factories;

internal static class BookingResponseFactory
{
    internal static PaginatedResponse<BookingResponse> FromPage(PaginatedResponse<BookingSnapshot> page, DateTime now) =>
        new(page.Items.Select(booking => FromSnapshot(booking, now)).ToArray(), page.Pagination);

    internal static BookingResponse FromCreated(Booking booking, Space space, Payment payment) =>
        new(booking.Id, booking.BookingNumber, space.Id, space.Name, space.Branch.Name,
            booking.StartAt, booking.EndAt, booking.TotalAmount, booking.Status.ToString(), booking.CancelledAt,
            payment.Method.ToString(), payment.Status.ToString(), booking.MemberDiscount);

    internal static BookingResponse FromSnapshot(BookingSnapshot booking, DateTime now) =>
        new(booking.Id, booking.BookingNumber, booking.SpaceId, booking.SpaceName, booking.BranchName,
            booking.StartAt, booking.EndAt, booking.TotalAmount, booking.StatusAt(now).ToString(), booking.CancelledAt,
            booking.PaymentMethod?.ToString(), booking.PaymentStatus?.ToString(), booking.MemberDiscount);
}

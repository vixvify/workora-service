using Workora.Application.Bookings;
using Workora.Application.Common.Time;
using Workora.Application.Portal;
using Workora.Application.Repositories;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Application.Services;

public sealed class BookingService(IBookingRepository bookings, IPortalCatalogRepository catalog, TimeProvider clock)
{
    public async Task<BookingResponse[]> ListAsync(Guid userId, int offset, int limit, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return (await bookings.ListAsync(userId, offset, limit, ct)).Select(booking => ToResponse(booking, now)).ToArray();
    }

    public async Task<BookingResponse?> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        await bookings.FindAsync(userId, id, ct) is { } booking
            ? ToResponse(booking, clock.GetUtcNow().UtcDateTime)
            : null;

    public async Task<BookingResult> CreateAsync(Guid userId, BookingRequest request, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        if (request.Date < BangkokTime.DateAt(now) || request.Date == DateOnly.MaxValue
            || request.StartHour is < 0 or > 23 || request.DurationHours is < 1 or > 24)
            return new(null, BookingError.InvalidTime);

        var space = await catalog.FindSpaceAsync(request.SpaceId, ct);
        if (space is null) return new(null, BookingError.NotFound);

        var endHour = request.StartHour + request.DurationHours;
        if (request.StartHour < HourlyBookingSchedule.OpeningHour(space.Branch) || endHour > space.Branch.CloseTime.Hour)
            return new(null, BookingError.InvalidTime);

        var startAt = BangkokTime.ToUtc(request.Date, request.StartHour);
        var amount = (decimal)SpacePricing.HourlyAmount(space.HourlyRate) * request.DurationHours;
        if (startAt < now || amount > SpacePricing.MaximumBookingAmount) return new(null, BookingError.InvalidTime);

        var id = Guid.NewGuid();
        var booking = new Booking
        {
            Id = id,
            BookingNumber = $"WK-{id:N}"[..30].ToUpperInvariant(),
            UserId = userId,
            SpaceId = space.Id,
            StartAt = startAt,
            EndAt = startAt.AddHours(request.DurationHours),
            TotalAmount = amount,
            Status = BookingStatus.Confirmed
        };
        booking.Payments.Add(new Payment
        {
            Amount = amount,
            Method = PaymentMethod.Mock,
            Status = PaymentStatus.Success,
            PaidAt = now
        });

        if (!await bookings.TryAddAsync(booking, now, ct)) return new(null, BookingError.SlotUnavailable);

        return new(new(booking.Id, booking.BookingNumber, space.Id, space.Name, space.Branch.Name,
            booking.StartAt, booking.EndAt, amount, nameof(BookingStatus.Confirmed), null,
            nameof(PaymentMethod.Mock), nameof(PaymentStatus.Success)), BookingError.None);
    }

    public async Task<BookingResult> CancelAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        await bookings.CancelAsync(userId, id, now, ct);
        var booking = await bookings.FindAsync(userId, id, ct);
        if (booking is null) return new(null, BookingError.NotFound);

        return booking.Status == BookingStatus.Cancelled
            ? new(ToResponse(booking, now), BookingError.None)
            : new(null, BookingError.CannotCancel);
    }

    private static BookingResponse ToResponse(BookingSnapshot booking, DateTime now)
    {
        var status = booking.Status switch
        {
            BookingStatus.Confirmed when booking.EndAt <= now => BookingStatus.Completed,
            BookingStatus.PendingPayment when booking.ExpiresAt <= now => BookingStatus.Expired,
            _ => booking.Status
        };

        return new(booking.Id, booking.BookingNumber, booking.SpaceId, booking.SpaceName, booking.BranchName,
            booking.StartAt, booking.EndAt, booking.TotalAmount, status.ToString(), booking.CancelledAt,
            booking.PaymentMethod?.ToString(), booking.PaymentStatus?.ToString());
    }
}

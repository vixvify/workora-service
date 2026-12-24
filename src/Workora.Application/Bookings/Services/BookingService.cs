using Workora.Application.Common.Contracts;
using Workora.Application.Common.Time;
using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Factories;
using Workora.Application.Bookings.Repositories;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Scheduling;
using Workora.Application.Common.Pricing;

namespace Workora.Application.Bookings.Services;

public sealed class BookingService(IBookingRepository bookings, IPortalCatalogRepository catalog, TimeProvider clock)
{
    public async Task<PaginatedResponse<BookingResponse>> ListAsync(Guid userId, int page, int pageSize, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var (items, totalItems) = await bookings.ListAsync(userId, page, pageSize, ct);
        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);
        var responses = items.Select(booking => BookingResponseFactory.FromSnapshot(booking, now)).ToArray();
        var pagination = new PaginationMeta(page, pageSize, totalItems, totalPages, page < totalPages, page > 1);
        return new(responses, pagination);
    }

    public async Task<BookingResponse?> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        await bookings.FindAsync(userId, id, ct) is { } booking
            ? BookingResponseFactory.FromSnapshot(booking, clock.GetUtcNow().UtcDateTime)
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
        var payment = new Payment
        {
            Amount = amount,
            Method = PaymentMethod.Mock,
            Status = PaymentStatus.Success,
            PaidAt = now
        };
        booking.Payments.Add(payment);

        if (!await bookings.TryAddAsync(booking, now, ct)) return new(null, BookingError.SlotUnavailable);

        return new(BookingResponseFactory.FromCreated(booking, space, payment), BookingError.None);
    }

    public async Task<BookingResult> CancelAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        await bookings.CancelAsync(userId, id, now, ct);
        var booking = await bookings.FindAsync(userId, id, ct);
        if (booking is null) return new(null, BookingError.NotFound);

        return booking.Status == BookingStatus.Cancelled
            ? new(BookingResponseFactory.FromSnapshot(booking, now), BookingError.None)
            : new(null, BookingError.CannotCancel);
    }
}

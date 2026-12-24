using Workora.Application.Common.Contracts;
using Workora.Application.Common.Time;
using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Factories;
using Workora.Application.Bookings.Errors;
using Workora.Application.Bookings.Repositories;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Errors;
using Workora.Application.Catalog.Scheduling;
using Workora.Application.Common.Pricing;

namespace Workora.Application.Bookings.Services;

public sealed class BookingService(IBookingRepository bookings, IPortalCatalogRepository catalog, TimeProvider clock)
{
    public async Task<PaginatedResponse<BookingResponse>> ListAsync(Guid userId, int page, int pageSize, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        return BookingResponseFactory.FromPage(await bookings.ListAsync(userId, page, pageSize, ct), now);
    }

    public async Task<BookingResponse> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        await bookings.FindAsync(userId, id, ct) is { } booking
            ? BookingResponseFactory.FromSnapshot(booking, clock.GetUtcNow().UtcDateTime)
            : throw BookingErrors.NotFound();

    public async Task<BookingResponse> CreateAsync(Guid userId, BookingRequest request, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        if (request.Date < BangkokTime.DateAt(now) || request.Date == DateOnly.MaxValue
            || request.StartHour is < 0 or > 23 || request.DurationHours is < 1 or > 24)
            throw BookingErrors.InvalidTime();

        var space = await catalog.FindSpaceAsync(request.SpaceId, ct);
        if (space is null) throw CatalogErrors.SpaceNotFound();

        var endHour = request.StartHour + request.DurationHours;
        if (request.StartHour < HourlyBookingSchedule.OpeningHour(space.Branch) || endHour > space.Branch.CloseTime.Hour)
            throw BookingErrors.InvalidTime();

        var startAt = BangkokTime.ToUtc(request.Date, request.StartHour);
        var amount = (decimal)SpacePricing.HourlyAmount(space.HourlyRate) * request.DurationHours;
        if (startAt < now || amount > SpacePricing.MaximumBookingAmount) throw BookingErrors.InvalidTime();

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

        try
        {
            await bookings.AddAsync(booking, now, ct);
        }
        catch (BookingSlotConflictException)
        {
            throw BookingErrors.SlotUnavailable();
        }

        return BookingResponseFactory.FromCreated(booking, space, payment);
    }

    public async Task<BookingResponse> CancelAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        await bookings.CancelAsync(userId, id, now, ct);
        var booking = await bookings.FindAsync(userId, id, ct);
        if (booking is null) throw BookingErrors.NotFound();

        return booking.Status == BookingStatus.Cancelled
            ? BookingResponseFactory.FromSnapshot(booking, now)
            : throw BookingErrors.CannotCancel();
    }
}

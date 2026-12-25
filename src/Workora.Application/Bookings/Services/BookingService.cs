using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Errors;
using Workora.Application.Bookings.Factories;
using Workora.Application.Bookings.Repositories;
using Workora.Application.Bookings.Validation;
using Workora.Application.Catalog.Errors;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Common.Contracts;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Application.Bookings.Services;

public sealed class BookingService(IBookingRepository bookings, ISpaceRepository spaces, TimeProvider clock,
    IBookingConflicts conflicts)
{
    public async Task<PaginatedResponse<BookingResponse>> ListAsync(Guid userId, int page, int pageSize, CancellationToken ct)
    {
        BookingSchema.ValidatePage(page, pageSize);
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
        BookingSchema.ValidateRequest(request, now);
        var space = await spaces.FindSpaceAsync(request.SpaceId, ct) ?? throw CatalogErrors.SpaceNotFound();
        var (startAt, amount) = BookingSchema.ResolveReservation(request, space, now);
        var payment = new Payment
        {
            Amount = amount,
            Method = PaymentMethod.Mock,
            Status = PaymentStatus.Success,
            PaidAt = now
        };
        var booking = Booking.CreateConfirmed(userId, space.Id, startAt, startAt.AddHours(request.DurationHours), payment);

        try
        {
            await bookings.AddAsync(booking, space.UpdatedAt, space.Branch.UpdatedAt, now, ct);
        }
        catch (Exception error) when (conflicts.IsOverlappingBooking(error) || conflicts.IsStaleUpdate(error))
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

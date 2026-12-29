using Workora.Application.Memberships.Contracts;
using Workora.Application.Memberships.Services;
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
    IBookingConflicts conflicts, MembershipService memberships)
{
    public async Task<PaginatedResponse<BookingResponse>> ListAsync(Guid userId, int page, int pageSize, BookingFilter filter, CancellationToken ct)
    {
        BookingSchema.ValidatePage(page, pageSize, filter);
        var now = clock.GetUtcNow().UtcDateTime;
        return BookingResponseFactory.FromPage(await bookings.ListAsync(userId, page, pageSize, filter, now, ct), now);
    }

    private async Task<BookingSnapshot> GetOwnedBookingAsync(Guid userId, Guid id, CancellationToken ct) =>
        await bookings.FindAsync(userId, id, ct) ?? throw BookingErrors.NotFound();

    public async Task<BookingResponse> FindAsync(Guid userId, Guid id, CancellationToken ct) =>
        BookingResponseFactory.FromSnapshot(await GetOwnedBookingAsync(userId, id, ct), clock.GetUtcNow().UtcDateTime);

    public async Task<byte[]> ExportCalendarAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var booking = await GetOwnedBookingAsync(userId, id, ct);
        var now = clock.GetUtcNow().UtcDateTime;
        BookingSchema.ValidateCalendar(booking, now);
        return BookingCalendarFactory.Create(booking, now);
    }

    public async Task<BookingQuote> QuoteAsync(Guid userId, BookingRequest request, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var (_, startAt, _, quote) = await PriceAsync(userId, request, now, ct);
        var blockingWindows = await spaces.ListBlockingWindowsAsync([request.SpaceId], startAt,
            startAt.AddHours(request.DurationHours), now, ct);
        if (blockingWindows.Length > 0) throw BookingErrors.SlotUnavailable();
        return quote;
    }

    private async Task<(Space Space, DateTime StartAt, Coverage Coverage, BookingQuote Quote)> PriceAsync(
        Guid userId, BookingRequest request, DateTime now, CancellationToken ct)
    {
        BookingSchema.ValidateRequest(request, now);
        var space = await spaces.FindSpaceAsync(request.SpaceId, ct) ?? throw CatalogErrors.SpaceNotFound();
        var (startAt, amount) = BookingSchema.ResolveReservation(request, space, now);
        var coverage = await memberships.GetCoverageAsync(userId, space, request.Date, startAt, request.DurationHours, now, ct);
        var discount = amount / request.DurationHours * coverage.Hours;
        return (space, startAt, coverage, new(amount, discount, amount - discount, coverage.Hours));
    }

    public async Task<BookingResponse> CreateAsync(Guid userId, BookingRequest request, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var (space, startAt, coverage, quote) = await PriceAsync(userId, request, now, ct);
        BookingSchema.ValidateQuote(request, quote);
        var payment = new Payment
        {
            Amount = quote.TotalAmount,
            Method = PaymentMethod.Mock,
            Status = PaymentStatus.Success,
            PaidAt = now
        };
        var booking = Booking.CreateConfirmed(userId, space.Id, startAt, startAt.AddHours(request.DurationHours),
            payment, coverage.Membership?.Id, coverage.Hours, quote.MemberDiscount, coverage.DeskDate);

        try
        {
            await bookings.AddAsync(booking, coverage.Membership?.UsageVersion, space.UpdatedAt, space.Branch.UpdatedAt, now, ct);
        }
        catch (Exception error) when (conflicts.IsStaleUpdate(error))
        {
            throw BookingErrors.QuoteChanged();
        }
        catch (Exception error) when (conflicts.IsOverlappingBooking(error))
        {
            throw BookingErrors.SlotUnavailable();
        }

        return BookingResponseFactory.FromCreated(booking, space, payment);
    }

    public async Task<BookingResponse> CancelAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        await bookings.CancelAsync(userId, id, now, ct);
        var booking = await GetOwnedBookingAsync(userId, id, ct);

        return booking.Status == BookingStatus.Cancelled
            ? BookingResponseFactory.FromSnapshot(booking, now)
            : throw BookingErrors.CannotCancel();
    }
}

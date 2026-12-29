using Workora.Application.Bookings.Contracts;
using Workora.Application.Bookings.Errors;
using Workora.Application.Catalog.Scheduling;
using Workora.Application.Common.Pagination;
using Workora.Application.Common.Pricing;
using Workora.Application.Common.Time;
using Workora.Application.Common.Validation;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Application.Bookings.Validation;

internal static class BookingSchema
{
    internal static void ValidateCalendar(BookingSnapshot booking, DateTime now)
    {
        if (booking.StatusAt(now) != BookingStatus.Confirmed) throw BookingErrors.NotFound();
    }

    internal static void ValidateQuote(BookingRequest request, BookingQuote quote)
    {
        if (request.ExpectedTotal is { } expected && expected != quote.TotalAmount)
            throw BookingErrors.QuoteChanged();
    }

    internal static void ValidatePage(int page, int pageSize, BookingFilter filter)
    {
        if (!Enum.IsDefined(filter) || !Pagination.IsValidRequest(page, pageSize))
            throw BookingErrors.InvalidPage();
    }

    internal static void ValidateRequest(BookingRequest request, DateTime now)
    {
        if (!ReservationTimeSchema.IsDate(request.Date) || request.Date < BangkokTime.DateAt(now)
            || !ReservationTimeSchema.IsStartHour(request.StartHour) || !ReservationTimeSchema.IsDuration(request.DurationHours))
            throw BookingErrors.InvalidTime();
    }

    internal static (DateTime StartAt, decimal TotalAmount) ResolveReservation(BookingRequest request, Space space, DateTime now)
    {
        var endHour = request.StartHour + request.DurationHours;
        if (request.StartHour < HourlyBookingSchedule.OpeningHour(space.Branch) || endHour > space.Branch.CloseTime.Hour)
            throw BookingErrors.InvalidTime();

        var startAt = BangkokTime.ToUtc(request.Date, request.StartHour);
        var amount = (decimal)SpacePricing.HourlyAmount(space.HourlyRate) * request.DurationHours;
        if (startAt < now || amount > SpacePricing.MaximumBookingAmount)
            throw BookingErrors.InvalidTime();

        return (startAt, amount);
    }
}

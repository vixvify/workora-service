using Workora.Application.Common.Time;
using Workora.Domain.Entities;
using Workora.Application.Catalog.Contracts;

namespace Workora.Application.Catalog.Scheduling;

internal static class HourlyBookingSchedule
{
    internal static int OpeningHour(Branch branch) =>
        branch.OpenTime.Hour + (branch.OpenTime == new TimeOnly(branch.OpenTime.Hour, 0) ? 0 : 1);

    internal static bool HasFullHour(Branch branch) => OpeningHour(branch) < branch.CloseTime.Hour;

    internal static IEnumerable<AvailabilitySlot> GetSlots(Branch branch, DateOnly date, DateTime now,
        IEnumerable<BookingWindow> windows)
    {
        var bookings = windows.ToArray();
        for (var hour = OpeningHour(branch); hour < branch.CloseTime.Hour; hour++)
        {
            var start = BangkokTime.ToUtc(date, hour);
            var end = start.AddHours(1);
            var status = start < now ? "elapsed"
                : bookings.Any(booking => booking.StartAt < end && booking.EndAt > start) ? "booked"
                : "available";
            yield return new(hour, status == "available", status);
        }
    }
}

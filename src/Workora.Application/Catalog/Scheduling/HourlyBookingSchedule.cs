using Workora.Application.Common.Time;
using Workora.Domain.Entities;
using Workora.Application.Catalog.Contracts;

namespace Workora.Application.Catalog.Scheduling;

internal static class HourlyBookingSchedule
{
    private static int OpeningHour(TimeOnly open) =>
        open.Hour + (open.Ticks % TimeSpan.TicksPerHour == 0 ? 0 : 1);

    internal static int OpeningHour(Branch branch) => OpeningHour(branch.OpenTime);

    internal static bool HasFullHour(TimeOnly open, TimeOnly close) => OpeningHour(open) < close.Hour;

    internal static bool HasFullHour(Branch branch) => HasFullHour(branch.OpenTime, branch.CloseTime);

    internal static int? FindStartHour(IEnumerable<AvailabilitySlot> slots, int? requestedHour, int duration)
    {
        var consecutive = 0;
        var previousHour = -1;
        foreach (var slot in slots)
        {
            if (consecutive > 0 && slot.Hour != previousHour + 1) consecutive = 0;
            previousHour = slot.Hour;
            if (requestedHour is { } start)
            {
                if (slot.Hour < start) continue;
                if (!slot.Available || slot.Hour != start + consecutive) return null;
            }
            consecutive = slot.Available ? consecutive + 1 : 0;
            if (consecutive == duration) return slot.Hour - duration + 1;
        }
        return null;
    }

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

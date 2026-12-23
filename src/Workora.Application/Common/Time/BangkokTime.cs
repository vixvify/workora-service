namespace Workora.Application.Common.Time;

internal static class BangkokTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Bangkok");

    internal static DateOnly DateAt(DateTime utcTime) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcTime, Zone));

    internal static DateTime ToUtc(DateOnly date, int hour) =>
        TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(new TimeOnly(hour, 0)), Zone);

    internal static (DateTime Start, DateTime End) DayBounds(DateOnly date) =>
        (ToUtc(date, 0), ToUtc(date.AddDays(1), 0));
}

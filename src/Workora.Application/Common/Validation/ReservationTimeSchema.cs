namespace Workora.Application.Common.Validation;

public static class ReservationTimeSchema
{
    public const int FirstHour = 0;
    public const int LastHour = 23;
    public const int MinimumDuration = 1;
    public const int MaximumDuration = 24;

    public static bool IsDate(DateOnly date) => date < DateOnly.MaxValue;
    public static bool IsStartHour(int hour) => hour is >= FirstHour and <= LastHour;
    public static bool IsDuration(int hours) => hours is >= MinimumDuration and <= MaximumDuration;
}

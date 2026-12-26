namespace Workora.Application.Admin.Contracts;

public sealed record AdminOverview(int Branches, int ActiveBranches, int Spaces, int ActiveSpaces,
    int ActiveMembers, int TodayBookings, decimal TodayBookingValue, int TodayCancellations);

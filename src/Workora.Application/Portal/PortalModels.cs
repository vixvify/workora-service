using Workora.Domain.Enums;

namespace Workora.Application.Portal;

public sealed record BranchResponse(Guid Id, string Name, string District, string Transit, string Address,
    string Description, string Image, string ImageAlt, int OpenHour, int CloseHour, double[] Coordinates);

public sealed record SpaceResponse(Guid Id, string Name, string Type, Guid BranchId, string Description,
    string Image, string ImageAlt, int Capacity, int HourlyPrice, string[] Amenities);

public sealed record SpaceSearch(Guid? BranchId, SpaceType? Type, DateOnly? Date, int? Time, int? People, int? MaxPrice);
public sealed record AvailabilitySlot(int Hour, bool Available, string Status);
public sealed record BookingWindow(Guid SpaceId, DateTime StartAt, DateTime EndAt);
public sealed record MembershipPlan(string Id, string Name, string Description, int MonthlyPrice,
    int MeetingHours, bool AllBranches, int? DeskDays = null);
public sealed record Promotion(string Id, string Title, string Offer, string Description, string[] Terms);
public sealed record Faq(string Id, string Question, string Answer);
public sealed record ContactInfo(string Name, string Email, string Address, string? Phone = null);

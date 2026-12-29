using Workora.Domain.Enums;

namespace Workora.Application.Catalog.Contracts;

public sealed record BranchResponse(Guid Id, string Name, string District, string Transit, string Address,
    string Description, string Image, string ImageAlt, int OpenHour, int CloseHour, double[] Coordinates);

public sealed record SpaceResponse(Guid Id, string Name, string Type, Guid BranchId, string Description,
    string Image, string ImageAlt, int Capacity, int HourlyPrice, string[] Amenities, int? MatchingStartHour);

public sealed record SpaceSearch(Guid? BranchId, SpaceType? Type, DateOnly? Date, int? Time, int? People, int? MaxPrice,
    int? DurationHours = null);
public sealed record AvailabilitySlot(int Hour, bool Available, string Status);
public sealed record BookingWindow(Guid SpaceId, DateTime StartAt, DateTime EndAt);

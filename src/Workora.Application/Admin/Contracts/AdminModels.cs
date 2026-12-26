using Workora.Application.Bookings.Contracts;
using Workora.Domain.Enums;

namespace Workora.Application.Admin.Contracts;

public sealed record BranchInput(string Name, string Address, string? District, string? Transit,
    string? Description, double? Latitude, double? Longitude, TimeOnly OpenTime, TimeOnly CloseTime,
    bool IsActive, string? ImageAlt, bool RemoveImage = false, DateTime? UpdatedAt = null);

public sealed record SpaceInput(Guid BranchId, string Name, string? Description, SpaceType Type, int Floor,
    int Capacity, decimal HourlyRate, string[]? Amenities, SpaceStatus Status, string? ImageAlt,
    bool RemoveImage = false, DateTime? UpdatedAt = null);

public sealed record AdminBranch(Guid Id, string Name, string Address, string? District, string? Transit,
    string? Description, double? Latitude, double? Longitude, string OpenTime, string CloseTime,
    bool IsActive, string? ImageUrl, string? ImageAlt, DateTime UpdatedAt);

public sealed record AdminSpace(Guid Id, Guid BranchId, string BranchName, string Name, string? Description,
    string Type, int Floor, int Capacity, decimal HourlyRate, string[] Amenities, string Status,
    string? ImageUrl, string? ImageAlt, DateTime UpdatedAt);

public sealed record AdminBookingQuery(Guid? BranchId, DateOnly? Date, int Page, int PageSize,
    BookingFilter Filter, string? Search);

public sealed record AdminBookingRecord(Guid Id, string BookingNumber, string BranchName, string SpaceName,
    string CustomerEmail, DateTime StartAt, DateTime EndAt, decimal TotalAmount, BookingStatus Status, DateTime? ExpiresAt);

public sealed record AdminBooking(Guid Id, string BookingNumber, string BranchName, string SpaceName,
    string CustomerEmail, DateTime StartAt, DateTime EndAt, decimal TotalAmount, string Status);

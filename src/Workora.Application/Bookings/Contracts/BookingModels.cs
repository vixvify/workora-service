using Workora.Domain.Enums;

namespace Workora.Application.Bookings.Contracts;

public sealed record BookingRequest(Guid SpaceId, DateOnly Date, int StartHour, int DurationHours);

public sealed record BookingSnapshot(Guid Id, string BookingNumber, Guid SpaceId, string SpaceName, string BranchName,
    DateTime StartAt, DateTime EndAt, decimal TotalAmount, BookingStatus Status, DateTime? ExpiresAt,
    DateTime? CancelledAt, PaymentMethod? PaymentMethod, PaymentStatus? PaymentStatus);

public sealed record BookingResponse(Guid Id, string BookingNumber, Guid SpaceId, string SpaceName, string BranchName,
    DateTime StartAt, DateTime EndAt, decimal TotalAmount, string Status, DateTime? CancelledAt,
    string? PaymentMethod, string? PaymentStatus);

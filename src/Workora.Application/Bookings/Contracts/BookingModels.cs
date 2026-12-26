using Workora.Domain.Enums;

namespace Workora.Application.Bookings.Contracts;

public sealed record BookingRequest(Guid SpaceId, DateOnly Date, int StartHour, int DurationHours,
    decimal? ExpectedTotal = null);

public sealed record BookingQuote(decimal Subtotal, decimal MemberDiscount, decimal TotalAmount, int CoveredHours);

public sealed record BookingSnapshot(Guid Id, string BookingNumber, Guid SpaceId, string SpaceName, string BranchName,
    DateTime StartAt, DateTime EndAt, decimal TotalAmount, BookingStatus Status, DateTime? ExpiresAt,
    DateTime? CancelledAt, PaymentMethod? PaymentMethod, PaymentStatus? PaymentStatus, decimal MemberDiscount)
{
    internal BookingStatus StatusAt(DateTime now) => Status switch
    {
        BookingStatus.Confirmed when EndAt <= now => BookingStatus.Completed,
        BookingStatus.PendingPayment when ExpiresAt <= now => BookingStatus.Expired,
        _ => Status
    };
}

public sealed record BookingResponse(Guid Id, string BookingNumber, Guid SpaceId, string SpaceName, string BranchName,
    DateTime StartAt, DateTime EndAt, decimal TotalAmount, string Status, DateTime? CancelledAt,
    string? PaymentMethod, string? PaymentStatus, decimal MemberDiscount);

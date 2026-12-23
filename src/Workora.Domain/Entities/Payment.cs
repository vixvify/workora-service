using Workora.Domain.Enums;

namespace Workora.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime? PaidAt { get; set; }

    public Booking Booking { get; set; } = null!;
}

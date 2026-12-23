using Workora.Domain.Enums;

namespace Workora.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public required string BookingNumber { get; set; }
    public Guid UserId { get; set; }
    public Guid SpaceId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public DateTime? ExpiresAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public User User { get; set; } = null!;
    public Space Space { get; set; } = null!;
    public ICollection<Payment> Payments { get; } = new List<Payment>();
}

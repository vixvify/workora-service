using Workora.Domain.Enums;

namespace Workora.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public required string BookingNumber { get; set; }
    public Guid UserId { get; set; }
    public Guid SpaceId { get; set; }
    public Guid? MembershipId { get; init; }
    public DateOnly? DeskDate { get; init; }
    public int CoveredHours { get; init; }
    public decimal MemberDiscount { get; init; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public DateTime? ExpiresAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public User User { get; set; } = null!;
    public Space Space { get; set; } = null!;
    public ICollection<Payment> Payments { get; } = new List<Payment>();

    public static Booking CreateConfirmed(Guid userId, Guid spaceId, DateTime startAt, DateTime endAt, Payment payment,
        Guid? membershipId = null, int coveredHours = 0, decimal memberDiscount = 0, DateOnly? deskDate = null)
    {
        var id = Guid.NewGuid();
        var booking = new Booking
        {
            Id = id,
            BookingNumber = $"WK-{id:N}"[..30].ToUpperInvariant(),
            UserId = userId,
            SpaceId = spaceId,
            StartAt = startAt,
            EndAt = endAt,
            DeskDate = deskDate,
            MembershipId = membershipId,
            CoveredHours = coveredHours,
            MemberDiscount = memberDiscount,
            TotalAmount = payment.Amount,
            Status = BookingStatus.Confirmed
        };
        booking.Payments.Add(payment);
        return booking;
    }
}

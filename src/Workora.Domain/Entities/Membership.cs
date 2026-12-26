using Workora.Domain.Enums;

namespace Workora.Domain.Entities;

public sealed class Membership : BaseEntity
{
    public Guid UserId { get; init; }
    public required string PlanId { get; init; }
    public required string PlanName { get; init; }
    public Guid? BranchId { get; init; }
    public Branch? Branch { get; init; }
    public DateOnly StartsOn { get; init; }
    public DateOnly EndsBefore { get; init; }
    public int? DeskDays { get; init; }
    public int MeetingHours { get; init; }
    public int AmountPaid { get; init; }
    public PaymentMethod PaymentMethod { get; init; } = PaymentMethod.Mock;
    public int UsageVersion { get; set; }
}

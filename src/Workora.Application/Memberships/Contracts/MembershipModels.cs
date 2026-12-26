using Workora.Application.Content.Contracts;
using Workora.Domain.Entities;

namespace Workora.Application.Memberships.Contracts;

public sealed record EnrollRequest(MembershipPlan Plan, Guid? BranchId);
public sealed record BenefitUse(DateTime StartAt, DateTime EndAt, DateOnly? DeskDate, int Hours);
public sealed record MembershipUsage(Membership Membership, BenefitUse[] Uses)
{
    internal int DaysUsed => Uses.Where(x => x.DeskDate != null).Select(x => x.DeskDate).Distinct().Count();
    internal int HoursUsed => Uses.Where(x => x.DeskDate == null).Sum(x => x.Hours);
}
public sealed record MembershipResponse(Guid Id, string PlanName, string? BranchName, DateOnly StartsOn,
    DateOnly LastDay, int? DeskDays, int UsedDays, int MeetingHours, int UsedHours, int AmountPaid, string PaymentMethod);
public sealed record MembershipAccount(MembershipResponse? Current, MembershipResponse[] History);
public sealed record Coverage(Membership? Membership, int Hours, DateOnly? DeskDate)
{
    public static readonly Coverage None = new(null, 0, null);
}

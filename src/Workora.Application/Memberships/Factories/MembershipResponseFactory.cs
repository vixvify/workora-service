using Workora.Domain.Entities;
using Workora.Application.Memberships.Contracts;

namespace Workora.Application.Memberships.Factories;

internal static class MembershipResponseFactory
{
    internal static MembershipAccount Account(MembershipUsage[] items, DateOnly today) =>
        new(items.Where(x => x.Membership.StartsOn <= today && today < x.Membership.EndsBefore)
                .Select(FromUsage).SingleOrDefault(),
            items.Where(x => x.Membership.EndsBefore <= today).Select(FromUsage).ToArray());

    internal static MembershipResponse FromEnrollment(Membership membership, string? branchName) =>
        FromUsage(new(membership, [])) with { BranchName = branchName };

    internal static MembershipResponse FromUsage(MembershipUsage usage)
    {
        var membership = usage.Membership;
        return new(membership.Id, membership.PlanName, membership.Branch?.Name, membership.StartsOn,
            membership.EndsBefore.AddDays(-1), membership.DeskDays, usage.DaysUsed, membership.MeetingHours,
            usage.HoursUsed, membership.AmountPaid, membership.PaymentMethod.ToString());
    }
}

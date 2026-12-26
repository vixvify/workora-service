using Workora.Application.Content.Contracts;
using Workora.Application.Memberships.Contracts;
using Workora.Application.Memberships.Errors;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Application.Memberships.Validation;

internal static class MembershipSchema
{
    internal static MembershipPlan Resolve(EnrollRequest request, MembershipPlan[] plans, Branch? branch)
    {
        // Compare all displayed terms, then take the authoritative catalog record.
        var plan = plans.SingleOrDefault(x => x == request.Plan) ?? throw MembershipErrors.Changed();
        if (plan.AllBranches ? request.BranchId.HasValue : branch is null)
            throw MembershipErrors.Branch();
        return plan;
    }

    internal static Coverage ResolveCoverage(MembershipUsage? usage, Space space, DateOnly date,
        DateTime startAt, int duration)
    {
        if (usage is not { Membership: var membership } || date < membership.StartsOn || date >= membership.EndsBefore
            || membership.BranchId is { } branch && branch != space.BranchId)
            return Coverage.None;

        if (space.Type == SpaceType.MeetingRoom)
        {
            var hours = Math.Min(duration, membership.MeetingHours - usage.HoursUsed);
            return hours > 0 ? new(membership, hours, null) : Coverage.None;
        }

        if (space.Type != SpaceType.HotDesk) return Coverage.None;
        var sameDay = usage.Uses.Where(x => x.DeskDate == date).ToArray();
        if (sameDay.Any(x => x.StartAt < startAt.AddHours(duration) && x.EndAt > startAt)
            || sameDay.Length == 0 && membership.DeskDays is { } limit && usage.DaysUsed >= limit)
            return Coverage.None;

        return new(membership, duration, date);
    }
}

using Workora.Application.Common.Errors;

namespace Workora.Application.Memberships.Errors;

public interface IMembershipConflicts
{
    bool IsStaleUpdate(Exception error);
    bool IsOverlappingMembership(Exception error);
}

internal static class MembershipErrors
{
    internal static ModuleException Active() =>
        new(ErrorKind.Conflict, "MEMBERSHIP_ACTIVE", "You already have an active membership.");
    internal static ModuleException Changed() =>
        new(ErrorKind.Conflict, "PLAN_CHANGED", "Review the current plan, branch and price.");
    internal static ModuleException Branch() =>
        new(ErrorKind.InvalidInput, "MEMBERSHIP_BRANCH", "Choose an available branch for this plan.");
}

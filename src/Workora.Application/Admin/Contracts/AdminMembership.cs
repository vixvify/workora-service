namespace Workora.Application.Admin.Contracts;

public sealed record AdminMembershipQuery(int Page, int PageSize, string? Search, bool Expired);
public sealed record AdminMembership(Guid Id, string Email, string PlanName, string? BranchName,
    DateOnly StartsOn, DateOnly LastDay, int AmountPaid);

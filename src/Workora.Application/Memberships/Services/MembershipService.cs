using Workora.Application.Catalog.Repositories;
using Workora.Application.Common.Time;
using Workora.Application.Content.Services;
using Workora.Application.Memberships.Contracts;
using Workora.Application.Memberships.Errors;
using Workora.Application.Memberships.Factories;
using Workora.Application.Memberships.Repositories;
using Workora.Application.Memberships.Validation;
using Workora.Domain.Entities;

namespace Workora.Application.Memberships.Services;

public sealed class MembershipService(IMembershipRepository repository, IBranchRepository branches,
    ContentService content, IMembershipConflicts conflicts, TimeProvider clock)
{
    public async Task<MembershipAccount> GetAsync(Guid userId, CancellationToken ct) =>
        MembershipResponseFactory.Account(await repository.ListAsync(userId, ct),
            BangkokTime.DateAt(clock.GetUtcNow().UtcDateTime));

    public async Task<MembershipResponse> EnrollAsync(Guid userId, EnrollRequest request, CancellationToken ct)
    {
        var branch = request.BranchId is { } id ? await branches.FindBranchAsync(id, ct) : null;
        var (plans, revision) = await content.GetOfferAsync(ct);
        var plan = MembershipSchema.Resolve(request, plans, branch);
        var today = BangkokTime.DateAt(clock.GetUtcNow().UtcDateTime);
        var membership = new Membership
        {
            UserId = userId, PlanId = plan.Id, PlanName = plan.Name, BranchId = branch?.Id,
            StartsOn = today, EndsBefore = today.AddMonths(1), AmountPaid = plan.MonthlyPrice,
            DeskDays = plan.DeskDays, MeetingHours = plan.MeetingHours
        };
        try
        {
            await repository.AddAsync(membership, revision, branch?.UpdatedAt, ct);
        }
        catch (Exception error) when (conflicts.IsStaleUpdate(error))
        {
            throw MembershipErrors.Changed();
        }
        catch (Exception error) when (conflicts.IsOverlappingMembership(error))
        {
            throw MembershipErrors.Active();
        }
        return MembershipResponseFactory.FromEnrollment(membership, branch?.Name);
    }

    internal async Task<Coverage> GetCoverageAsync(Guid userId, Space space, DateOnly date, DateTime startAt,
        int hours, DateTime now, CancellationToken ct) =>
        MembershipSchema.ResolveCoverage(await repository.CurrentAsync(userId, BangkokTime.DateAt(now), ct),
            space, date, startAt, hours);
}

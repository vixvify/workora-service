using Microsoft.EntityFrameworkCore;
using Workora.Application.Memberships.Contracts;
using Workora.Application.Memberships.Repositories;
using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Infrastructure.Data;

namespace Workora.Infrastructure.Repositories.Memberships;

internal sealed class MembershipRepository(ApplicationDbContext db) : IMembershipRepository
{
    private IQueryable<MembershipUsage> Usage(Guid userId, DateOnly? today = null) =>
        from membership in db.Memberships.Include(x => x.Branch).AsNoTracking()
        where membership.UserId == userId && (today == null || membership.StartsOn <= today && today < membership.EndsBefore)
        orderby membership.StartsOn descending
        select new MembershipUsage(membership, db.Bookings
            .Where(b => b.MembershipId == membership.Id
                && (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed))
            .Select(b => new BenefitUse(b.StartAt, b.EndAt, b.DeskDate, b.CoveredHours)).ToArray());

    public Task<MembershipUsage[]> ListAsync(Guid userId, CancellationToken ct) =>
        Usage(userId).ToArrayAsync(ct);

    public async Task<MembershipUsage?> CurrentAsync(Guid userId, DateOnly today, CancellationToken ct) =>
        (await Usage(userId, today).ToArrayAsync(ct)).SingleOrDefault();

    public async Task AddAsync(Membership membership, Guid revision, DateTime? branchRevision,
        CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        // Also protects the first publication, when there is no row to lock yet.
        await db.Database.ExecuteSqlRawAsync("LOCK TABLE portal_publications IN SHARE MODE", ct);
        var current = await db.Publications.Select(x => x.Revision).SingleOrDefaultAsync(ct);
        if (current != revision) throw new DbUpdateConcurrencyException();
        if (membership.BranchId is { } branchId)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM branches WHERE id = {branchId} FOR SHARE", ct);
            if (!await db.Branches.AnyAsync(x => x.Id == branchId && x.UpdatedAt == branchRevision, ct))
                throw new DbUpdateConcurrencyException();
        }

        db.Memberships.Add(membership);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}

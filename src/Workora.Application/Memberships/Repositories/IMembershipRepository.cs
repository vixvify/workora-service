using Workora.Application.Memberships.Contracts;
using Workora.Domain.Entities;

namespace Workora.Application.Memberships.Repositories;

public interface IMembershipRepository
{
    Task<MembershipUsage[]> ListAsync(Guid userId, CancellationToken ct);
    Task<MembershipUsage?> CurrentAsync(Guid userId, DateOnly today, CancellationToken ct);
    Task AddAsync(Membership membership, Guid revision, DateTime? branchRevision, CancellationToken ct);
}

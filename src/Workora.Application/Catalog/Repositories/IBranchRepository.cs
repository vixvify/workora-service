using Workora.Domain.Entities;

namespace Workora.Application.Catalog.Repositories;

public interface IBranchRepository
{
    Task<Branch[]> ListBranchesAsync(CancellationToken ct);
    Task<Branch?> FindBranchAsync(Guid id, CancellationToken ct);
}

using Workora.Application.Admin.Contracts;
using Workora.Application.Common.Contracts;
using Workora.Domain.Entities;

namespace Workora.Application.Admin.Repositories;

public interface IAdminRepository
{
    Task<Branch[]> ListBranchesAsync(CancellationToken ct);
    Task<Branch?> FindBranchAsync(Guid id, CancellationToken ct);
    Task<Space[]> ListSpacesAsync(Guid? branchId, CancellationToken ct);
    Task<Space?> FindSpaceAsync(Guid id, CancellationToken ct);
    Task AddBranchAsync(Branch branch, CancellationToken ct);
    Task AddSpaceAsync(Space space, CancellationToken ct);
    Task UpdateBranchAsync(Branch branch, DateTime expected, CancellationToken ct);
    Task UpdateSpaceAsync(Space space, DateTime expected, CancellationToken ct);
    Task<PaginatedResponse<AdminBookingRecord>> ListBookingsAsync(AdminBookingQuery query, DateTime? from,
        DateTime? until, CancellationToken ct);
}

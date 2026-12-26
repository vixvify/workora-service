using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Repositories;
using Workora.Application.Admin.Validation;
using Workora.Application.Common.Contracts;
using Workora.Application.Common.Time;

namespace Workora.Application.Admin.Services;

public sealed class AdminMembershipService(IAdminRepository repository, TimeProvider clock)
{
    public Task<PaginatedResponse<AdminMembership>> ListAsync(AdminMembershipQuery query, CancellationToken ct)
    {
        AdminSearchSchema.Validate(query.Page, query.PageSize, query.Search);
        return repository.ListMembershipsAsync(query, BangkokTime.DateAt(clock.GetUtcNow().UtcDateTime), ct);
    }
}

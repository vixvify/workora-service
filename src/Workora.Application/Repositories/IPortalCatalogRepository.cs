using Workora.Application.Portal;
using Workora.Domain.Entities;

namespace Workora.Application.Repositories;

public interface IPortalCatalogRepository
{
    Task<Branch[]> ListBranchesAsync(CancellationToken cancellationToken);
    Task<Branch?> FindBranchAsync(Guid id, CancellationToken cancellationToken);
    Task<Space[]> ListSpacesAsync(SpaceSearch search, CancellationToken cancellationToken);
    Task<Space?> FindSpaceAsync(Guid id, CancellationToken cancellationToken);
    Task<BookingWindow[]> ListBlockingWindowsAsync(Guid[] spaceIds, DateTime from, DateTime until, DateTime now,
        CancellationToken cancellationToken);
}

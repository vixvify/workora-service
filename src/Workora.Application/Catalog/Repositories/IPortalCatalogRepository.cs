using Workora.Domain.Entities;
using Workora.Application.Catalog.Contracts;

namespace Workora.Application.Catalog.Repositories;

public interface IPortalCatalogRepository
{
    Task<Branch[]> ListBranchesAsync(CancellationToken cancellationToken);
    Task<Branch?> FindBranchAsync(Guid id, CancellationToken cancellationToken);
    Task<Space[]> ListSpacesAsync(SpaceSearch search, CancellationToken cancellationToken);
    Task<Space?> FindSpaceAsync(Guid id, CancellationToken cancellationToken);
    Task<BookingWindow[]> ListBlockingWindowsAsync(Guid[] spaceIds, DateTime from, DateTime until, DateTime now,
        CancellationToken cancellationToken);
}

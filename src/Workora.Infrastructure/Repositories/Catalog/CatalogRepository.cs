using Microsoft.EntityFrameworkCore;
using Workora.Domain.Entities;
using Workora.Domain.Enums;
using Workora.Infrastructure.Data;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Validation;

namespace Workora.Infrastructure.Repositories.Catalog;

internal sealed class CatalogRepository(ApplicationDbContext db) : IBranchRepository, ISpaceRepository
{
    private IQueryable<Branch> PublishedBranches => db.Branches.AsNoTracking()
        .Where(branch => branch.IsActive
            && branch.Latitude >= -CatalogValueSchemas.LatitudeLimit && branch.Latitude <= CatalogValueSchemas.LatitudeLimit
            && branch.Longitude >= -CatalogValueSchemas.LongitudeLimit && branch.Longitude <= CatalogValueSchemas.LongitudeLimit);

    private IQueryable<Space> PublishedSpaces => db.Spaces.AsNoTracking()
        .Where(space => space.Status == SpaceStatus.Active && PublishedBranches.Any(branch => branch.Id == space.BranchId))
        .Include(space => space.Branch);

    public Task<Branch[]> ListBranchesAsync(CancellationToken ct) =>
        PublishedBranches.OrderBy(branch => branch.Name).ThenBy(branch => branch.Id).ToArrayAsync(ct);

    public Task<Branch?> FindBranchAsync(Guid id, CancellationToken ct) =>
        PublishedBranches.SingleOrDefaultAsync(branch => branch.Id == id, ct);

    public Task<Space[]> ListSpacesAsync(SpaceSearch search, CancellationToken ct)
    {
        var spaces = PublishedSpaces;
        if (search.BranchId is { } branch) spaces = spaces.Where(space => space.BranchId == branch);
        if (search.Type is { } type) spaces = spaces.Where(space => space.Type == type);
        if (search.People is { } people) spaces = spaces.Where(space => space.Capacity >= people);
        if (search.MaxPrice is { } maxPrice) spaces = spaces.Where(space => space.HourlyRate <= maxPrice);

        return spaces.OrderBy(space => space.Name).ThenBy(space => space.Id).ToArrayAsync(ct);
    }

    public Task<Space?> FindSpaceAsync(Guid id, CancellationToken ct) =>
        PublishedSpaces.SingleOrDefaultAsync(space => space.Id == id, ct);

    public Task<BookingWindow[]> ListBlockingWindowsAsync(Guid[] spaceIds, DateTime from, DateTime until, DateTime now,
        CancellationToken ct) => db.Bookings.AsNoTracking()
        .Where(booking => spaceIds.Contains(booking.SpaceId) && booking.StartAt < until && booking.EndAt > from
            && (booking.Status == BookingStatus.Confirmed
                || (booking.Status == BookingStatus.PendingPayment && booking.ExpiresAt > now)))
        .Select(booking => new BookingWindow(booking.SpaceId, booking.StartAt, booking.EndAt))
        .ToArrayAsync(ct);
}

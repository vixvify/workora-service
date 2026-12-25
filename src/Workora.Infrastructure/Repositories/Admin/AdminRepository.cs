using Microsoft.EntityFrameworkCore;
using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Repositories;
using Workora.Application.Common.Contracts;
using Workora.Application.Common.Pagination;
using Workora.Domain.Entities;
using Workora.Infrastructure.Data;

namespace Workora.Infrastructure.Repositories.Admin;

internal sealed class AdminRepository(ApplicationDbContext db) : IAdminRepository
{
    public Task<Branch[]> ListBranchesAsync(CancellationToken ct) =>
        db.Branches.AsNoTracking().OrderBy(branch => branch.Name).ThenBy(branch => branch.Id).ToArrayAsync(ct);

    public Task<Branch?> FindBranchAsync(Guid id, CancellationToken ct) =>
        db.Branches.AsNoTracking().SingleOrDefaultAsync(branch => branch.Id == id, ct);

    public Task<Space[]> ListSpacesAsync(Guid? branchId, CancellationToken ct) =>
        db.Spaces.AsNoTracking().Include(space => space.Branch)
            .Where(space => branchId == null || space.BranchId == branchId)
            .OrderBy(space => space.Branch.Name).ThenBy(space => space.Name).ThenBy(space => space.Id).ToArrayAsync(ct);

    public Task<Space?> FindSpaceAsync(Guid id, CancellationToken ct) =>
        db.Spaces.AsNoTracking().Include(space => space.Branch).SingleOrDefaultAsync(space => space.Id == id, ct);

    public async Task AddBranchAsync(Branch branch, CancellationToken ct)
    {
        db.Branches.Add(branch);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddSpaceAsync(Space space, CancellationToken ct)
    {
        db.Spaces.Add(space);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateBranchAsync(Branch branch, DateTime expected, CancellationToken ct)
    {
        branch.UpdatedAt = NextRevision(expected);
        var affected = await db.Branches.Where(item => item.Id == branch.Id && item.UpdatedAt == expected)
            .ExecuteUpdateAsync(set => set
                .SetProperty(item => item.Name, branch.Name)
                .SetProperty(item => item.Address, branch.Address)
                .SetProperty(item => item.District, branch.District)
                .SetProperty(item => item.Transit, branch.Transit)
                .SetProperty(item => item.Description, branch.Description)
                .SetProperty(item => item.Latitude, branch.Latitude)
                .SetProperty(item => item.Longitude, branch.Longitude)
                .SetProperty(item => item.OpenTime, branch.OpenTime)
                .SetProperty(item => item.CloseTime, branch.CloseTime)
                .SetProperty(item => item.IsActive, branch.IsActive)
                .SetProperty(item => item.ImageUrl, branch.ImageUrl)
                .SetProperty(item => item.ImageAlt, branch.ImageAlt)
                .SetProperty(item => item.UpdatedAt, branch.UpdatedAt), ct);
        if (affected == 0) throw new DbUpdateConcurrencyException();
    }

    public async Task UpdateSpaceAsync(Space space, DateTime expected, CancellationToken ct)
    {
        space.UpdatedAt = NextRevision(expected);
        var affected = await db.Spaces.Where(item => item.Id == space.Id && item.UpdatedAt == expected)
            .ExecuteUpdateAsync(set => set
                .SetProperty(item => item.Name, space.Name)
                .SetProperty(item => item.Description, space.Description)
                .SetProperty(item => item.Type, space.Type)
                .SetProperty(item => item.Floor, space.Floor)
                .SetProperty(item => item.Capacity, space.Capacity)
                .SetProperty(item => item.HourlyRate, space.HourlyRate)
                .SetProperty(item => item.Amenities, space.Amenities)
                .SetProperty(item => item.Status, space.Status)
                .SetProperty(item => item.ImageUrl, space.ImageUrl)
                .SetProperty(item => item.ImageAlt, space.ImageAlt)
                .SetProperty(item => item.UpdatedAt, space.UpdatedAt), ct);
        if (affected == 0) throw new DbUpdateConcurrencyException();
    }

    public async Task<PaginatedResponse<AdminBookingRecord>> ListBookingsAsync(AdminBookingQuery query, DateTime? from,
        DateTime? until, CancellationToken ct)
    {
        var bookings = db.Bookings.AsNoTracking()
            .Where(booking => (query.BranchId == null || booking.Space.BranchId == query.BranchId)
                && (from == null || booking.EndAt > from) && (until == null || booking.StartAt < until));
        var (offset, metadata) = Pagination.Resolve(query.Page, query.PageSize, await bookings.CountAsync(ct));
        var items = await bookings.OrderByDescending(booking => booking.StartAt).ThenByDescending(booking => booking.Id)
            .Skip(offset).Take(metadata.PageSize)
            .Select(booking => new AdminBookingRecord(booking.Id, booking.BookingNumber, booking.Space.Branch.Name,
                booking.Space.Name, booking.User.Email, booking.StartAt, booking.EndAt, booking.TotalAmount,
                booking.Status, booking.ExpiresAt)).ToArrayAsync(ct);
        return new(items, metadata);
    }

    private static DateTime NextRevision(DateTime expected)
    {
        var ticks = Math.Max(DateTime.UtcNow.Ticks, expected.Ticks + 10);
        return new DateTime(ticks - ticks % 10, DateTimeKind.Utc);
    }
}

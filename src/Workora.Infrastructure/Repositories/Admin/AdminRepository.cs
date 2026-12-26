using Workora.Domain.Enums;
using Workora.Infrastructure.Repositories.Bookings;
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
    public async Task<PaginatedResponse<AdminMembership>> ListMembershipsAsync(AdminMembershipQuery query,
        DateOnly today, CancellationToken ct)
    {
        var members = from m in db.Memberships.AsNoTracking()
                      join user in db.Users on m.UserId equals user.Id
                      where m.StartsOn <= today && (m.EndsBefore <= today) == query.Expired
                      select new { Membership = m, user.Email };
        if (query.Search?.Trim() is { Length: > 0 } term)
        {
            var search = term.ToLowerInvariant();
            members = members.Where(x => x.Membership.PlanName.ToLower().Contains(search)
                || EF.Functions.Collate(x.Email, "C").ToLower().Contains(search));
        }

        var (offset, metadata) = Pagination.Resolve(query.Page, query.PageSize, await members.CountAsync(ct));
        var items = await members.OrderByDescending(x => x.Membership.CreatedAt).ThenBy(x => x.Membership.Id)
            .Skip(offset).Take(metadata.PageSize)
            .Select(x => new AdminMembership(x.Membership.Id, x.Email, x.Membership.PlanName,
                x.Membership.Branch == null ? null : x.Membership.Branch.Name, x.Membership.StartsOn,
                x.Membership.EndsBefore.AddDays(-1), x.Membership.AmountPaid)).ToArrayAsync(ct);
        return new(items, metadata);
    }

    public async Task<AdminOverview> OverviewAsync(DateOnly today, DateTime start, DateTime end, CancellationToken ct)
    {
        var day = db.Bookings.Where(b => b.StartAt >= start && b.StartAt < end);
        var valid = day.Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed);
        return new(await db.Branches.CountAsync(ct), await db.Branches.CountAsync(b => b.IsActive, ct),
            await db.Spaces.CountAsync(ct), await db.Spaces.CountAsync(s => s.Status == SpaceStatus.Active && s.Branch.IsActive, ct),
            await db.Memberships.CountAsync(m => m.StartsOn <= today && today < m.EndsBefore, ct),
            await valid.CountAsync(ct), await valid.SumAsync(b => b.TotalAmount, ct),
            await day.CountAsync(b => b.Status == BookingStatus.Cancelled, ct));
    }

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
        DateTime? until, DateTime now, CancellationToken ct)
    {
        var bookings = db.Bookings.AsNoTracking().FilterBy(query.Filter, now)
            .Where(booking => (query.BranchId == null || booking.Space.BranchId == query.BranchId)
                && (from == null || booking.EndAt > from) && (until == null || booking.StartAt < until));
        if (query.Search?.Trim() is { Length: > 0 } term)
        {
            var search = term.ToLowerInvariant();
            bookings = bookings.Where(b => b.BookingNumber.ToLower().Contains(search)
                || b.Space.Name.ToLower().Contains(search)
                || EF.Functions.Collate(b.User.Email, "C").ToLower().Contains(search));
        }
        var (offset, metadata) = Pagination.Resolve(query.Page, query.PageSize, await bookings.CountAsync(ct));
        var items = await bookings.SortByTime(query.Filter)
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

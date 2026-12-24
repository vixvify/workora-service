using Workora.Application.Common.Time;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Errors;
using Workora.Application.Catalog.Factories;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Scheduling;

namespace Workora.Application.Catalog.Services;

public sealed class PortalCatalogService(IPortalCatalogRepository repository, TimeProvider clock)
{
    public async Task<BranchResponse[]> GetBranchesAsync(CancellationToken ct) =>
        (await repository.ListBranchesAsync(ct)).Where(HourlyBookingSchedule.HasFullHour)
            .Select(CatalogResponseFactory.ToBranch).ToArray();

    public async Task<BranchResponse> GetBranchAsync(Guid id, CancellationToken ct) =>
        await repository.FindBranchAsync(id, ct) is { } branch && HourlyBookingSchedule.HasFullHour(branch)
            ? CatalogResponseFactory.ToBranch(branch)
            : throw CatalogErrors.BranchNotFound();

    public async Task<SpaceResponse> GetSpaceAsync(Guid id, CancellationToken ct) =>
        await repository.FindSpaceAsync(id, ct) is { } space && HourlyBookingSchedule.HasFullHour(space.Branch)
            ? CatalogResponseFactory.ToSpace(space)
            : throw CatalogErrors.SpaceNotFound();

    public async Task<SpaceResponse[]> GetSpacesAsync(SpaceSearch search, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var today = BangkokTime.DateAt(now);
        var date = search.Date ?? (search.Time.HasValue ? today : null);
        if (date < today) return [];

        var spaces = (await repository.ListSpacesAsync(search, ct))
            .Where(space => HourlyBookingSchedule.HasFullHour(space.Branch)).ToArray();
        if (date is null || spaces.Length == 0) return spaces.Select(CatalogResponseFactory.ToSpace).ToArray();

        var windows = await GetDayWindowsAsync(spaces.Select(space => space.Id).ToArray(), date.Value, now, ct);
        var bySpace = windows.ToLookup(window => window.SpaceId);
        return spaces.Where(space => HourlyBookingSchedule.GetSlots(space.Branch, date.Value, now, bySpace[space.Id])
                .Any(slot => slot.Available && (search.Time is null || search.Time == slot.Hour)))
            .Select(CatalogResponseFactory.ToSpace).ToArray();
    }

    public async Task<AvailabilitySlot[]> GetAvailabilityAsync(Guid id, DateOnly date, CancellationToken ct)
    {
        var space = await repository.FindSpaceAsync(id, ct);
        if (space is null || !HourlyBookingSchedule.HasFullHour(space.Branch)) throw CatalogErrors.SpaceNotFound();

        var now = clock.GetUtcNow().UtcDateTime;
        if (date < BangkokTime.DateAt(now)) return [];

        var windows = await GetDayWindowsAsync([id], date, now, ct);
        return HourlyBookingSchedule.GetSlots(space.Branch, date, now, windows).ToArray();
    }

    private Task<BookingWindow[]> GetDayWindowsAsync(Guid[] ids, DateOnly date, DateTime now, CancellationToken ct)
    {
        var (start, end) = BangkokTime.DayBounds(date);
        return repository.ListBlockingWindowsAsync(ids, start, end, now, ct);
    }
}

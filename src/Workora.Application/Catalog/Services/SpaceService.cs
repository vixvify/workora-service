using Workora.Application.Common.Time;
using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Errors;
using Workora.Application.Catalog.Factories;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Scheduling;
using Workora.Application.Catalog.Validation;

namespace Workora.Application.Catalog.Services;

public sealed class SpaceService(ISpaceRepository repository, TimeProvider clock)
{
    public async Task<SpaceResponse> GetSpaceAsync(Guid id, CancellationToken ct) =>
        await repository.FindSpaceAsync(id, ct) is { } space && HourlyBookingSchedule.HasFullHour(space.Branch)
            ? CatalogResponseFactory.ToSpace(space)
            : throw CatalogErrors.SpaceNotFound();

    public async Task<SpaceResponse[]> SearchSpacesAsync(SpaceSearch? search, CancellationToken ct)
    {
        if (search is null) return [];
        SpaceSearchSchema.ValidateSearch(search);

        var now = clock.GetUtcNow().UtcDateTime;
        var today = BangkokTime.DateAt(now);
        var date = search.Date ?? (search.Time.HasValue || search.DurationHours.HasValue ? today : null);
        if (date < today) return [];

        var spaces = (await repository.ListSpacesAsync(search, ct))
            .Where(space => HourlyBookingSchedule.HasFullHour(space.Branch)).ToArray();
        if (date is null || spaces.Length == 0) return spaces.Select(space => CatalogResponseFactory.ToSpace(space)).ToArray();

        var windows = await GetDayWindowsAsync(spaces.Select(space => space.Id).ToArray(), date.Value, now, ct);
        var bySpace = windows.ToLookup(window => window.SpaceId);
        var matches = new List<SpaceResponse>();
        foreach (var space in spaces)
        {
            var slots = HourlyBookingSchedule.GetSlots(space.Branch, date.Value, now, bySpace[space.Id]);
            var start = HourlyBookingSchedule.FindStartHour(slots, search.Time, search.DurationHours ?? 1);
            if (start.HasValue) matches.Add(CatalogResponseFactory.ToSpace(space, start));
        }
        return matches.ToArray();
    }

    public async Task<AvailabilitySlot[]> GetAvailabilityAsync(Guid id, DateOnly date, CancellationToken ct)
    {
        SpaceSearchSchema.ValidateDate(date);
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

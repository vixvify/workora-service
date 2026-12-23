using Workora.Application.Portal;
using Workora.Application.Repositories;
using Workora.Domain.Entities;
using Workora.Domain.Enums;

namespace Workora.Application.Services;

public sealed class PortalCatalogService(IPortalCatalogRepository repository, TimeProvider clock)
{
    private static readonly TimeZoneInfo Bangkok = TimeZoneInfo.FindSystemTimeZoneById("Asia/Bangkok");

    public async Task<BranchResponse[]> GetBranchesAsync(CancellationToken ct) =>
        (await repository.ListBranchesAsync(ct)).Where(HasFullHour).Select(ToBranch).ToArray();

    public async Task<BranchResponse?> GetBranchAsync(Guid id, CancellationToken ct) =>
        await repository.FindBranchAsync(id, ct) is { } branch && HasFullHour(branch) ? ToBranch(branch) : null;

    public async Task<SpaceResponse?> GetSpaceAsync(Guid id, CancellationToken ct) =>
        await repository.FindSpaceAsync(id, ct) is { } space && HasFullHour(space.Branch) ? ToSpace(space) : null;

    public async Task<SpaceResponse[]> GetSpacesAsync(SpaceSearch search, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, Bangkok));
        var date = search.Date ?? (search.Time.HasValue ? today : null);
        if (date < today) return [];

        var spaces = (await repository.ListSpacesAsync(search, ct)).Where(space => HasFullHour(space.Branch)).ToArray();
        if (date is null || spaces.Length == 0) return spaces.Select(ToSpace).ToArray();

        var windows = await DayWindowsAsync(spaces.Select(space => space.Id).ToArray(), date.Value, ct);
        var bySpace = windows.ToLookup(window => window.SpaceId);
        return spaces.Where(space => Slots(space.Branch, date.Value, now, bySpace[space.Id])
                .Any(slot => slot.Available && (search.Time is null || search.Time == slot.Hour)))
            .Select(ToSpace).ToArray();
    }

    public async Task<AvailabilitySlot[]?> GetAvailabilityAsync(Guid id, DateOnly date, CancellationToken ct)
    {
        var space = await repository.FindSpaceAsync(id, ct);
        if (space is null || !HasFullHour(space.Branch)) return null;
        var now = clock.GetUtcNow().UtcDateTime;
        if (date < DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, Bangkok))) return [];

        var windows = await DayWindowsAsync([id], date, ct);
        return Slots(space.Branch, date, now, windows).ToArray();
    }

    private Task<BookingWindow[]> DayWindowsAsync(Guid[] ids, DateOnly date, CancellationToken ct) =>
        repository.ListBlockingWindowsAsync(ids, ToUtc(date, 0), ToUtc(date.AddDays(1), 0), ct);

    private static bool HasFullHour(Branch branch) => FirstHour(branch) < branch.CloseTime.Hour;

    private static IEnumerable<AvailabilitySlot> Slots(Branch branch, DateOnly date, DateTime now,
        IEnumerable<BookingWindow> windows)
    {
        var bookings = windows.ToArray();
        for (var hour = FirstHour(branch); hour < branch.CloseTime.Hour; hour++)
        {
            var start = ToUtc(date, hour);
            var end = start.AddHours(1);
            yield return new(hour, start >= now && !bookings.Any(booking => booking.StartAt < end && booking.EndAt > start));
        }
    }

    private static DateTime ToUtc(DateOnly date, int hour) =>
        TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(new TimeOnly(hour, 0)), Bangkok);

    private static int FirstHour(Branch branch) =>
        branch.OpenTime.Hour + (branch.OpenTime == new TimeOnly(branch.OpenTime.Hour, 0) ? 0 : 1);

    private static BranchResponse ToBranch(Branch branch) => new(branch.Id, branch.Name, branch.District ?? "",
        branch.Transit ?? "", branch.Address, branch.Description ?? "", Image(branch.ImageUrl, "lounge"),
        branch.ImageAlt ?? branch.Name, FirstHour(branch), branch.CloseTime.Hour,
        [branch.Latitude!.Value, branch.Longitude!.Value]);

    private static SpaceResponse ToSpace(Space space)
    {
        var (type, image) = space.Type switch
        {
            SpaceType.HotDesk => ("desk", "shared-desk"),
            SpaceType.MeetingRoom => ("meeting", "meeting-room"),
            SpaceType.PrivateOffice => ("office", "private-office"),
            _ => throw new InvalidOperationException("Unsupported space type.")
        };
        return new(space.Id, space.Name, type, space.BranchId, space.Description ?? "",
            Image(space.ImageUrl, image), space.ImageAlt ?? space.Name, space.Capacity,
            (int)decimal.Ceiling(space.HourlyRate), space.Amenities);
    }

    private static string Image(string? image, string fallback)
    {
        if (image is not null && ((image.StartsWith('/') && !image.StartsWith("//", StringComparison.Ordinal)
            && !image.Contains('\\')) || (image.StartsWith("https://", StringComparison.Ordinal)
            && Uri.TryCreate(image, UriKind.Absolute, out var url) && url.UserInfo.Length == 0)))
        {
            return image;
        }

        return $"/images/workora/{fallback}.webp";
    }
}

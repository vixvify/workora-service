using Workora.Application.Admin.Contracts;
using Workora.Application.Admin.Repositories;
using Workora.Application.Common.Time;

namespace Workora.Application.Admin.Services;

public sealed class AdminOverviewService(IAdminRepository repository, TimeProvider clock)
{
    public Task<AdminOverview> GetAsync(CancellationToken ct)
    {
        var today = BangkokTime.DateAt(clock.GetUtcNow().UtcDateTime);
        var (start, end) = BangkokTime.DayBounds(today);
        return repository.OverviewAsync(today, start, end, ct);
    }
}

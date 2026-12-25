using Workora.Application.Catalog.Contracts;
using Workora.Application.Catalog.Errors;
using Workora.Application.Catalog.Factories;
using Workora.Application.Catalog.Repositories;
using Workora.Application.Catalog.Scheduling;

namespace Workora.Application.Catalog.Services;

public sealed class BranchService(IBranchRepository repository)
{
    public async Task<BranchResponse[]> GetBranchesAsync(CancellationToken ct) =>
        (await repository.ListBranchesAsync(ct)).Where(HourlyBookingSchedule.HasFullHour)
            .Select(CatalogResponseFactory.ToBranch).ToArray();

    public async Task<BranchResponse> GetBranchAsync(Guid id, CancellationToken ct) =>
        await repository.FindBranchAsync(id, ct) is { } branch && HourlyBookingSchedule.HasFullHour(branch)
            ? CatalogResponseFactory.ToBranch(branch)
            : throw CatalogErrors.BranchNotFound();
}

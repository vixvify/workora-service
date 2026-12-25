using Workora.Application.Common.Contracts;

namespace Workora.Application.Common.Pagination;

public static class Pagination
{
    public const int MaxPage = 100000;
    public const int MaxPageSize = 100;

    public static bool IsValidRequest(int page, int pageSize) =>
        page is >= 1 and <= MaxPage && pageSize is >= 1 and <= MaxPageSize;

    public static (int Offset, PaginationMeta Meta) Resolve(int page, int pageSize, int totalItems)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(totalItems);

        var totalPages = totalItems / pageSize + (totalItems % pageSize == 0 ? 0 : 1);
        var currentPage = Math.Min(page, Math.Max(1, totalPages));

        return ((currentPage - 1) * pageSize, new(currentPage, pageSize, totalItems, totalPages,
            currentPage < totalPages, currentPage > 1));
    }
}

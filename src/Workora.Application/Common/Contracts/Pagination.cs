namespace Workora.Application.Common.Contracts;

public sealed record PaginationMeta(
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages,
    bool HasNextPage,
    bool HasPreviousPage);

public sealed record PaginatedResponse<T>(
    IReadOnlyList<T> Items,
    PaginationMeta Pagination);

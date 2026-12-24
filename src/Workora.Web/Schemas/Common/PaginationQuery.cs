using System.ComponentModel.DataAnnotations;
using Workora.Application.Common.Pagination;

namespace Workora.Web.Schemas.Common;

public sealed class PaginationQuery
{
    [Range(1, Pagination.MaxPage)]
    public int Page { get; init; } = 1;

    [Range(1, Pagination.MaxPageSize)]
    public int PageSize { get; init; } = 20;
}

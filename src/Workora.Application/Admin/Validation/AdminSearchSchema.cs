using Workora.Application.Admin.Errors;
using Workora.Application.Common.Pagination;

namespace Workora.Application.Admin.Validation;

internal static class AdminSearchSchema
{
    internal static void Validate(int page, int pageSize, string? search)
    {
        if (!Pagination.IsValidRequest(page, pageSize) || search is { Length: > 150 } || search?.Any(char.IsControl) == true)
            throw AdminErrors.InvalidInput("Enter a valid search term and page.");
    }
}

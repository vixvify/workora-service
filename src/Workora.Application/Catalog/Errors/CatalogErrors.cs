using Workora.Application.Common.Errors;

namespace Workora.Application.Catalog.Errors;

internal static class CatalogErrors
{
    internal static ModuleException BranchNotFound() =>
        new(ErrorKind.NotFound, "BRANCH_NOT_FOUND", "Branch was not found.");

    internal static ModuleException SpaceNotFound() =>
        new(ErrorKind.NotFound, "SPACE_NOT_FOUND", "Space was not found.");

    internal static ModuleException InvalidSearch() =>
        new(ErrorKind.InvalidInput, "VALIDATION_ERROR", "Enter valid space search or availability filters.");
}

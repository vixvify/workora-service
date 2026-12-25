using Workora.Application.Common.Errors;

namespace Workora.Application.Admin.Errors;

public static class AdminErrors
{
    public static ModuleException InvalidInput(string message) => new(ErrorKind.InvalidInput, "VALIDATION_ERROR", message);
    internal static ModuleException NotFound() => new(ErrorKind.NotFound, "ADMIN_RECORD_NOT_FOUND", "The record was not found.");
    internal static ModuleException DuplicateSpace() => new(ErrorKind.Conflict, "SPACE_NAME_EXISTS", "A space already uses this name in the branch.");
    internal static ModuleException Changed() => new(ErrorKind.Conflict, "STALE_UPDATE", "The record changed. Reload and try again.");
    internal static ModuleException ImageUnavailable() => new(ErrorKind.Unavailable, "IMAGE_UNAVAILABLE", "Image storage is temporarily unavailable.");
}

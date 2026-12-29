using Workora.Application.Common.Errors;

namespace Workora.Application.Admin.Errors;

public static class AdminErrors
{
    public static ModuleException MissingRecord() =>
        ModuleException.Validation("Supply a record to save.");

    public static ModuleException InvalidRecord() =>
        ModuleException.Validation("Some record fields have an invalid format.");

    public static ModuleException InvalidImageSize() =>
        ModuleException.Validation("Use an image up to 5 MB.");

    internal static ModuleException InvalidBranch() =>
        ModuleException.Validation("Enter a valid branch name, address, and description.");

    internal static ModuleException InvalidHours() =>
        ModuleException.Validation("Branch hours must be in order and an active branch must offer at least one full booking hour.");

    internal static ModuleException InvalidCoordinates() =>
        ModuleException.Validation("Enter valid map coordinates for the branch.");

    internal static ModuleException InvalidSpace() =>
        ModuleException.Validation("Enter a valid space, rate, capacity, and amenities.");

    internal static ModuleException MissingRevision() =>
        ModuleException.Validation("The record revision is required.");

    internal static ModuleException InvalidImage() =>
        ModuleException.Validation("Use a JPEG, PNG, or WebP image up to 5 MB.");

    internal static ModuleException InvalidImageFormat() =>
        ModuleException.Validation("The image bytes do not match JPEG, PNG, or WebP.");

    internal static ModuleException InvalidBookingFilters() =>
        ModuleException.Validation("Enter valid booking filters and page.");

    internal static ModuleException InvalidSearch() =>
        ModuleException.Validation("Enter a valid search term and page.");

    internal static ModuleException BranchChange() =>
        ModuleException.Validation("An existing space cannot move to another branch.");

    internal static ModuleException ConflictingImage() =>
        ModuleException.Validation("Choose either a replacement image or removal.");

    internal static ModuleException NotFound() =>
        new(ErrorKind.NotFound, "ADMIN_RECORD_NOT_FOUND", "The record was not found.");

    internal static ModuleException DuplicateSpace() =>
        new(ErrorKind.Conflict, "SPACE_NAME_EXISTS", "A space already uses this name in the branch.");

    internal static ModuleException Changed() =>
        new(ErrorKind.Conflict, "STALE_UPDATE", "The record changed. Reload and try again.");

    internal static ModuleException ImageUnavailable() =>
        new(ErrorKind.Unavailable, "IMAGE_UNAVAILABLE", "Image storage is temporarily unavailable.");
}

using Workora.Application.Common.Errors;

namespace Workora.Application.Content.Errors;

internal static class ContentErrors
{
    internal static ModuleException InvalidPublication() =>
        new(ErrorKind.InvalidInput, "VALIDATION_ERROR", "Check the content fields and item identifiers.");

    internal static ModuleException Changed() =>
        new(ErrorKind.Conflict, "STALE_UPDATE", "Reload the publication before saving changes.");

    internal static ModuleException ContactUnavailable() =>
        new(ErrorKind.Unavailable, "CONTACT_UNAVAILABLE", "Contact information is not configured.");

    internal static ModuleException InvalidConfiguration() =>
        new(ErrorKind.Unavailable, "CONTENT_UNAVAILABLE", "Content is temporarily unavailable.");
}

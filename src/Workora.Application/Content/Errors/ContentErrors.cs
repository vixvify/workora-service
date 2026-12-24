using Workora.Application.Common.Errors;

namespace Workora.Application.Content.Errors;

internal static class ContentErrors
{
    internal static ModuleException ContactUnavailable() =>
        new(ErrorKind.Unavailable, "CONTACT_UNAVAILABLE", "Contact information is not configured.");
}

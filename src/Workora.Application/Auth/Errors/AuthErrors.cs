using Workora.Application.Common.Errors;

namespace Workora.Application.Auth.Errors;

internal static class AuthErrors
{
    internal static ModuleException InvalidRegistration() =>
        new(ErrorKind.InvalidInput, "VALIDATION_ERROR", "Enter a valid name, email, and password.");

    internal static ModuleException WeakPassword() =>
        new(ErrorKind.InvalidInput, "WEAK_PASSWORD", "Choose a password different from your name or email address.");

    internal static ModuleException EmailAlreadyExists() =>
        new(ErrorKind.Conflict, "EMAIL_ALREADY_EXISTS", "An account already exists for this email.");

    internal static ModuleException InvalidCredentials() =>
        new(ErrorKind.Unauthorized, "INVALID_CREDENTIALS", "Invalid email or password.");

    internal static ModuleException GoogleUnavailable() =>
        new(ErrorKind.Unavailable, "GOOGLE_UNAVAILABLE", "Google sign-in is not configured.");

    internal static ModuleException GoogleFailed() =>
        new(ErrorKind.InvalidInput, "GOOGLE_AUTH_FAILED", "The Google authorization could not be completed.");
}

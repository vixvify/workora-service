namespace Workora.Application.Auth.Errors;

public sealed class AccountConflictException(Exception innerException)
    : Exception("An account with the same email or Google identity already exists.", innerException);

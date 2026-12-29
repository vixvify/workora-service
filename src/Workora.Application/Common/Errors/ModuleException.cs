namespace Workora.Application.Common.Errors;

public enum ErrorKind { InvalidInput, Unauthorized, NotFound, Conflict, Unavailable }

public sealed class ModuleException(ErrorKind kind, string code, string message) : Exception(message)
{
    public const string ValidationCode = "VALIDATION_ERROR";

    internal static ModuleException Validation(string message) =>
        new(ErrorKind.InvalidInput, ValidationCode, message);

    public ErrorKind Kind { get; } = kind;
    public string Code { get; } = code;
}

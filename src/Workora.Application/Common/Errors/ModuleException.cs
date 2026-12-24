namespace Workora.Application.Common.Errors;
public enum ErrorKind { InvalidInput, Unauthorized, NotFound, Conflict, Unavailable }

public sealed class ModuleException(ErrorKind kind, string code, string message) : Exception(message)
{
    public ErrorKind Kind { get; } = kind;
    public string Code { get; } = code;
}

namespace Workora.Application.Auth.Errors;

public interface IAccountConflicts
{
    bool IsDuplicateAccount(Exception error);
}

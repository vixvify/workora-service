namespace Workora.Application.Admin.Errors;

public interface IAdminWriteConflicts
{
    bool IsDuplicateSpace(Exception error);
    bool IsStaleUpdate(Exception error);
    bool IsMissingBranch(Exception error);
}

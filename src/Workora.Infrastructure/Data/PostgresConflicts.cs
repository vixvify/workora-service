using Workora.Application.Memberships.Errors;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Workora.Application.Admin.Errors;
using Workora.Application.Auth.Errors;
using Workora.Application.Bookings.Errors;

namespace Workora.Infrastructure.Data;

internal sealed class PostgresConflicts : IAccountConflicts, IBookingConflicts, IAdminWriteConflicts, IMembershipConflicts
{
    public bool IsOverlappingMembership(Exception error) => GetPostgresException(error) is
    {
        SqlState: PostgresErrorCodes.ExclusionViolation,
        ConstraintName: "exclude_overlapping_memberships"
    };

    public bool IsDuplicateAccount(Exception error) => GetPostgresException(error) is
    {
        SqlState: PostgresErrorCodes.UniqueViolation,
        ConstraintName: "ux_users_email" or "ux_users_google_subject"
    };

    public bool IsOverlappingBooking(Exception error) => GetPostgresException(error) is
    {
        SqlState: PostgresErrorCodes.ExclusionViolation,
        ConstraintName: "exclude_overlapping_bookings"
    };

    public bool IsDuplicateSpace(Exception error) => GetPostgresException(error) is
    {
        SqlState: PostgresErrorCodes.UniqueViolation,
        ConstraintName: "ux_spaces_branch_id_name"
    };

    public bool IsStaleUpdate(Exception error) => error is DbUpdateConcurrencyException;

    public bool IsMissingBranch(Exception error) => GetPostgresException(error) is
    {
        SqlState: PostgresErrorCodes.ForeignKeyViolation,
        ConstraintName: "fk_spaces_branches_branch_id"
    };

    private static PostgresException? GetPostgresException(Exception error) => error switch
    {
        PostgresException postgres => postgres,
        DbUpdateException { InnerException: PostgresException postgres } => postgres,
        _ => null
    };
}

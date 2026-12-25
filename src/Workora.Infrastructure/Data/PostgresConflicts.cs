using Microsoft.EntityFrameworkCore;
using Npgsql;
using Workora.Application.Auth.Errors;
using Workora.Application.Bookings.Errors;

namespace Workora.Infrastructure.Data;

internal sealed class PostgresConflicts : IAccountConflicts, IBookingConflicts
{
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

    private static PostgresException? GetPostgresException(Exception error) => error switch
    {
        PostgresException postgres => postgres,
        DbUpdateException { InnerException: PostgresException postgres } => postgres,
        _ => null
    };
}

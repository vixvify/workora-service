using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Workora.Application.Common.Validation;
using Workora.Domain.Enums;

namespace Workora.Infrastructure.Data;

public static class InitialAdmin
{
    public static async Task<string> PromoteAsync(IServiceProvider services, string email)
    {
        var normalized = EmailAddressSchema.Normalize(email);
        if (!EmailAddressSchema.IsValid(normalized))
            throw new InvalidOperationException("Supply the email of an existing active account.");

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync("LOCK TABLE users IN SHARE ROW EXCLUSIVE MODE");
        var user = await db.Users.SingleOrDefaultAsync(item => item.Email == normalized && item.IsActive)
            ?? throw new InvalidOperationException("The account does not exist or is inactive.");

        if (user.Role == UserRole.Admin) return "The account already has administrator access.";
        if (await db.Users.AnyAsync(item => item.Role == UserRole.Admin))
            throw new InvalidOperationException("Initial administrator setup has already been completed.");

        user.Role = UserRole.Admin;
        await db.AuthSessions.Where(session => session.UserId == user.Id).ExecuteDeleteAsync();
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return "Initial administrator assigned. Sign in again to use the admin area.";
    }
}

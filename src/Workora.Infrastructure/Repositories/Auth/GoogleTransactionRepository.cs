using Microsoft.EntityFrameworkCore;
using Workora.Domain.Entities;
using Workora.Infrastructure.Data;
using Workora.Application.Auth.Repositories;

namespace Workora.Infrastructure.Repositories.Auth;

internal sealed class GoogleTransactionRepository(ApplicationDbContext db) : IGoogleTransactionRepository
{
    public async Task AddGoogleTransactionAsync(GoogleAuthTransaction transaction, DateTime now, CancellationToken ct)
    {
        await db.GoogleAuthTransactions.Where(value => value.ExpiresAt <= now).ExecuteDeleteAsync(ct);
        db.GoogleAuthTransactions.Add(transaction);
        await db.SaveChangesAsync(ct);
    }

    public async Task<GoogleAuthTransaction?> TakeGoogleTransactionAsync(string tokenHash, string stateHash,
        string redirectUri, DateTime now, CancellationToken ct)
    {
        var matches = db.GoogleAuthTransactions.Where(value => value.TokenHash == tokenHash && value.StateHash == stateHash
            && value.RedirectUri == redirectUri && value.ExpiresAt > now);
        var transaction = await matches.AsNoTracking().SingleOrDefaultAsync(ct);
        return transaction is not null && await matches.ExecuteDeleteAsync(ct) == 1 ? transaction : null;
    }
}

using Workora.Domain.Entities;

namespace Workora.Application.Repositories;

public interface IGoogleTransactionRepository
{
    Task AddGoogleTransactionAsync(GoogleAuthTransaction transaction, DateTime now, CancellationToken ct);
    Task<GoogleAuthTransaction?> TakeGoogleTransactionAsync(string tokenHash, string stateHash, string redirectUri,
        DateTime now, CancellationToken ct);
}

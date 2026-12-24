using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Workora.Domain.Entities;
using Workora.Application.Auth.Integrations;

namespace Workora.Infrastructure.Integrations.Auth;

internal sealed class PasswordCredentials : IPasswordCredentials
{
    private readonly PasswordHasher<User> _hasher = new();
    private readonly User _dummy = new() { FirstName = "", LastName = "", Email = "" };
    private readonly string _dummyHash;

    public PasswordCredentials()
    {
        _dummyHash = _hasher.HashPassword(_dummy, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
    }

    public string Hash(User user, string password) => _hasher.HashPassword(user, password);

    public bool Verify(User? user, string password, out bool needsRehash)
    {
        var hash = user?.PasswordHash;
        var result = _hasher.VerifyHashedPassword(user ?? _dummy, hash ?? _dummyHash, password);
        needsRehash = result == PasswordVerificationResult.SuccessRehashNeeded;
        return hash is not null && result != PasswordVerificationResult.Failed;
    }
}

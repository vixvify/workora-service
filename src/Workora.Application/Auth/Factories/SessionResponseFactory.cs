using Workora.Domain.Entities;
using Workora.Application.Auth.Contracts;

namespace Workora.Application.Auth.Factories;

internal static class SessionResponseFactory
{
    internal static SessionResponse FromToken(string token, DateTime expiresAt) => new(token, expiresAt);

    internal static SessionIdentity FromUser(User user) => new(
        new(user.Id, AccountProfile.DisplayName(user), user.Email, user.Role.ToString()), user.Role);
}

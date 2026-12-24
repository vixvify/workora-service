using Workora.Domain.Entities;

namespace Workora.Application.Auth.Integrations;

public interface IPasswordCredentials
{
    string Hash(User user, string password);
    bool Verify(User? user, string password, out bool needsRehash);
}

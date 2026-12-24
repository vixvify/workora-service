using Workora.Application.Auth.Contracts;

namespace Workora.Application.Auth.Factories;

internal static class GoogleAuthResponseFactory
{
    internal static GoogleAuthorization CreateAuthorization(string url, string transaction) => new(url, transaction);
}

using System.Security.Cryptography;
using System.Text;

namespace Workora.Application.Auth.Security;

internal static class AuthTokens
{
    internal static string Create() => Base64Url(RandomNumberGenerator.GetBytes(32));

    internal static string Digest(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    internal static string CodeChallenge(string verifier) =>
        Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

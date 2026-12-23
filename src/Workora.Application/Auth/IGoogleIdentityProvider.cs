namespace Workora.Application.Auth;

public interface IGoogleIdentityProvider
{
    bool IsConfigured { get; }
    bool AllowsCallback(string redirectUri);
    string GetAuthorizationUrl(string redirectUri, string state, string nonce, string codeChallenge);
    Task<GoogleIdentity?> ExchangeAsync(string code, string redirectUri, string codeVerifier, string nonce,
        CancellationToken cancellationToken);
}

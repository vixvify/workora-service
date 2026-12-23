using System.Text.Json;
using Google.Apis.Auth;
using Microsoft.AspNetCore.WebUtilities;
using Workora.Application.Auth;

namespace Workora.Api.Auth;

public sealed class GoogleIdentityProvider(HttpClient http, IConfiguration configuration) : IGoogleIdentityProvider
{
    private const string AuthorizationEndpoint = "https://accounts.google.com/o/oauth2/v2/auth";
    private const string TokenEndpoint = "https://oauth2.googleapis.com/token";
    private string? ClientId => configuration["Authentication:Google:ClientId"];
    private string? ClientSecret => configuration["Authentication:Google:ClientSecret"];

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret)
        && configuration.GetSection("Authentication:Google:AllowedRedirectUris").GetChildren()
            .Any(entry => !string.IsNullOrWhiteSpace(entry.Value));

    public bool AllowsCallback(string redirectUri) => Uri.TryCreate(redirectUri, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || (uri.IsLoopback && uri.Scheme == Uri.UriSchemeHttp))
        && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0
        && configuration.GetSection("Authentication:Google:AllowedRedirectUris").GetChildren()
            .Any(entry => string.Equals(entry.Value, redirectUri, StringComparison.Ordinal));

    public string GetAuthorizationUrl(string redirectUri, string state, string nonce, string codeChallenge) =>
        QueryHelpers.AddQueryString(AuthorizationEndpoint, new Dictionary<string, string?>
        {
            ["client_id"] = ClientId, ["redirect_uri"] = redirectUri, ["response_type"] = "code",
            ["scope"] = "openid email profile", ["state"] = state, ["nonce"] = nonce,
            ["code_challenge"] = codeChallenge, ["code_challenge_method"] = "S256"
        });

    public async Task<GoogleIdentity?> ExchangeAsync(string code, string redirectUri, string codeVerifier, string nonce,
        CancellationToken ct)
    {
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = code, ["client_id"] = ClientId!, ["client_secret"] = ClientSecret!,
            ["redirect_uri"] = redirectUri, ["grant_type"] = "authorization_code", ["code_verifier"] = codeVerifier
        });

        using var response = await http.PostAsync(TokenEndpoint, form, ct);
        if (!response.IsSuccessStatusCode) return null;

        using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        if (!document.RootElement.TryGetProperty("id_token", out var token) || token.GetString() is not { } idToken) return null;

        try
        {
            var identity = await GoogleJsonWebSignature.ValidateAsync(idToken,
                new GoogleJsonWebSignature.ValidationSettings { Audience = [ClientId!] }).WaitAsync(ct);

            if (!identity.EmailVerified || string.IsNullOrWhiteSpace(identity.Email)
                || string.IsNullOrWhiteSpace(identity.Subject) || identity.Subject.Length > 255) return null;

            // Nonce is read only after Google has verified the ID token signature and claims.
            using var claims = JsonDocument.Parse(WebEncoders.Base64UrlDecode(idToken.Split('.')[1]));
            if (!claims.RootElement.TryGetProperty("nonce", out var claim) || claim.GetString() != nonce) return null;
            if (claims.RootElement.TryGetProperty("azp", out var party) && party.GetString() != ClientId) return null;

            return new(identity.Subject, identity.Email, identity.Name ?? "");
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}

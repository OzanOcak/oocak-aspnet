namespace oocak_aspnet.Services;

public interface IOAuthService
{
    Task<string> GetGoogleOAuthUrlAsync(string codeChallenge, string codeVerifier);
    Task<OAuthCallbackResult> HandleGoogleCallbackAsync(string code, string state);
    Task<(string? AccessToken, string? RefreshToken, string? RefreshTokenId, string? Username, string? Error)> LoginOAuthAsync(string accessTokenFromCookie);
}
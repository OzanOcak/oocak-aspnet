namespace oocak_aspnet.Services;

public record LoginResult(
    string? AccessToken, 
    string? RefreshToken, 
    string? RefreshTokenId, 
    string? Username, 
    string? ErrorMessage, 
    int StatusCode
);

public interface IAuthService
{
    Task<LoginResult> LoginAsync(string email, string password);
    Task<(bool Success, string? ErrorMessage)> InitiateRegistrationAsync(string username, string email, string password);

    Task<(bool Success, string? ErrorMessage)> VerifyEmailAsync(string otp);

    Task<LoginResult> RefreshTokenAsync(string refreshTokenId, string refreshTokenString);
}
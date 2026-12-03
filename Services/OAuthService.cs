using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using oocak_aspnet.Data;
using oocak_aspnet.Models;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace oocak_aspnet.Services;

public class OAuthProfile
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Picture { get; set; } = string.Empty;
}

public class OAuthService : IOAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;

    private static readonly ConcurrentDictionary<string, string> _codeVerifiers = new();
    private static readonly ConcurrentDictionary<string, OAuthProfile> _tempProfiles = new();

    public OAuthService(AppDbContext db, IConfiguration config, HttpClient httpClient)
    {
        _db = db;
        _config = config;
        _httpClient = httpClient;
    }

    public Task<string> GetGoogleOAuthUrlAsync(string codeChallenge, string codeVerifier)
    {
        var state = Guid.NewGuid().ToString("N");
        _codeVerifiers[state] = codeVerifier;

        var clientId = _config["Google:WebClientId"]!;
        var redirectUri = _config["Google:RedirectUri"]!;

        var url = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                  $"client_id={Uri.EscapeDataString(clientId)}" +
                  $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                  $"&response_type=code" +
                  $"&scope={Uri.EscapeDataString("profile email")}" +
                  $"&state={Uri.EscapeDataString(state)}" +
                  $"&code_challenge={Uri.EscapeDataString(codeChallenge)}" +
                  $"&code_challenge_method=S256" +
                  $"&access_type=offline" +
                  $"&prompt=consent";

        return Task.FromResult(url);
    }

    public async Task<OAuthCallbackResult> HandleGoogleCallbackAsync(string code, string state)
    {
        // 1. Validate state and get the code verifier
        if (!_codeVerifiers.TryRemove(state, out var codeVerifier))
            throw new Exception("Invalid or expired OAuth state");

        // 2. Exchange the code for Google tokens
        var tokenRequest = new Dictionary<string, string>
        {
            { "code", code },
            { "client_id", _config["Google:WebClientId"]! },
            { "client_secret", _config["Google:WebClientSecret"]! },
            { "redirect_uri", _config["Google:RedirectUri"]! },
            { "grant_type", "authorization_code" },
            { "code_verifier", codeVerifier }
        };

        var tokenResponse = await _httpClient.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(tokenRequest));
        if (!tokenResponse.IsSuccessStatusCode) 
            throw new Exception("Failed to exchange code for tokens");

        var tokenData = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>();
        var googleAccessToken = tokenData.GetProperty("access_token").GetString();

        // 3. Fetch the user's profile from Google
        var request = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v2/userinfo");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", googleAccessToken);
        var profileResponse = await _httpClient.SendAsync(request);
        
        if (!profileResponse.IsSuccessStatusCode) 
            throw new Exception("Failed to fetch user profile");

        var profileData = await profileResponse.Content.ReadFromJsonAsync<JsonElement>();
        
        var profileId = profileData.GetProperty("id").GetString()!;
        var profileEmail = profileData.GetProperty("email").GetString()!;
        var profileName = profileData.TryGetProperty("name", out var nameProp) ? nameProp.GetString() ?? "" : "";
        var profilePicture = profileData.TryGetProperty("picture", out var picProp) ? picProp.GetString() ?? "" : "";

        // 4. Save profile to memory temporarily for the /ologin route
        _tempProfiles[profileId] = new OAuthProfile
        {
            Id = profileId,
            Email = profileEmail,
            Name = profileName,
            Picture = profilePicture
        };

        // 5. Generate our short-lived internal token
        var jwtKey = _config["Jwt:AccessKey"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
       // var claims = new[] { new Claim("id", profileId) };
        //var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddSeconds(30), signingCredentials: credentials);
       // var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        // Add the token_type claim to separate it from normal access tokens
        var claims = new[] 
        { 
            new Claim("id", profileId),
            new Claim("token_type", "oauth_temp") 
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"], // <-- ADDED
            audience: _config["Jwt:Audience"], // <-- ADDED
            claims: claims,
            notBefore: DateTime.UtcNow, // <-- ADDED
            expires: DateTime.UtcNow.AddSeconds(30),
            signingCredentials: credentials
        );

        // 6. Return BOTH the token and the name so the controller can use them
        return new OAuthCallbackResult
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            Name = profileName
        };
    }
    public async Task<(string? AccessToken, string? RefreshToken, string? RefreshTokenId, string? Username, string? Error)> LoginOAuthAsync(string accessTokenFromCookie)
    {
        try
        {
                        var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:AccessKey"]!);
            
            var principal = tokenHandler.ValidateToken(accessTokenFromCookie, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true, // <-- ADDED
                ValidIssuer = _config["Jwt:Issuer"], // <-- ADDED
                ValidateAudience = true, // <-- ADDED
                ValidAudience = _config["Jwt:Audience"], // <-- ADDED
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out var validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            
            // Add the token type validation!
            var tokenType = jwtToken.Claims.FirstOrDefault(c => c.Type == "token_type")?.Value;
            if (tokenType != "oauth_temp")
                return (null, null, null, null, "Invalid token type");

            var profileId = jwtToken.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            
            if (profileId == null || !_tempProfiles.TryRemove(profileId, out var profile))
                return (null, null, null, null, "Invalid profile data");

            using var transaction = await _db.Database.BeginTransactionAsync();
            
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == profile.Email);
            
            if (user == null)
            {
                user = new User
                {
                    Username = !string.IsNullOrEmpty(profile.Name) ? profile.Name : profile.Email.Split('@')[0],
                    Email = profile.Email,
                    Password = "oauth_user_no_password",
                    Role = "user"
                };
                _db.Users.Add(user);
                await _db.SaveChangesAsync();

                _db.OAuthIdentities.Add(new OAuthIdentity
                {
                    Provider = "google",
                    ProviderUserId = profile.Id,
                    ProfilePicture = profile.Picture,
                    UserId = user.Id
                });
                await _db.SaveChangesAsync();
            }
            else
            {
                var identity = await _db.OAuthIdentities.FirstOrDefaultAsync(o => o.UserId == user.Id);
                if (identity == null)
                {
                    _db.OAuthIdentities.Add(new OAuthIdentity
                    {
                        Provider = "google",
                        ProviderUserId = profile.Id,
                        ProfilePicture = profile.Picture,
                        UserId = user.Id
                    });
                    await _db.SaveChangesAsync();
                }
            }

            string refreshTokenId = Guid.NewGuid().ToString();
            string accessToken = GenerateToken(user, _config["Jwt:AccessKey"]!, 2);
            string refreshToken = GenerateToken(user, _config["Jwt:RefreshKey"]!, 5 * 24 * 60);

            _db.Tokens.Add(new Token { UserId = user.Id, TokenId = refreshTokenId, Type = "session" });
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();

            return (accessToken, refreshToken, refreshTokenId, user.Username, null);
        }
        catch (Exception ex)
        {
            return (null, null, null, null, $"Authentication failed: {ex.Message}");
        }
    }

    private string GenerateToken(User user, string secretKey, int expiryMinutes)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] { new Claim("id", user.Id.ToString()), new Claim("role", user.Role) };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"], audience: _config["Jwt:Audience"],
            claims: claims, expires: DateTime.UtcNow.AddMinutes(expiryMinutes), signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class OAuthCallbackResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using oocak_aspnet.Data;
using oocak_aspnet.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Caching.Memory;


namespace oocak_aspnet.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly IMemoryCache _cache; 
    private readonly IEmailService _emailService;

    public AuthService(AppDbContext db, IConfiguration config, IMemoryCache cache, IEmailService emailService)
    {
        _db = db;
        _config = config;
        _cache = cache;
        _emailService = emailService;
    }

    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        // 1. Find the user
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        
        // 6 arguments: (AccessToken, RefreshToken, RefreshTokenId, Username, ErrorMessage, StatusCode)
        if (user == null) return new LoginResult(null, null, null, null, "User not found", 404);

        // 2. Check password
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            return new LoginResult(null, null, null, null, "Invalid password", 401);

        // 3. Delete existing refresh tokens for this user
        var existingTokens = _db.Tokens.Where(t => t.UserId == user.Id);
        _db.Tokens.RemoveRange(existingTokens);
        await _db.SaveChangesAsync();

        // 4. Generate tokens
        string refreshTokenId = Guid.NewGuid().ToString();
        string accessToken = GenerateToken(user, _config["Jwt:AccessKey"]!, 15); // 15 minutes
        string refreshToken = GenerateToken(user, _config["Jwt:RefreshKey"]!, 5 * 24 * 60); // 5 days

        // 5. Save the Refresh Token ID to the database
        var tokenRecord = new Token
        {
            UserId = user.Id,
            TokenId = refreshTokenId,
            Type = "session"
        };
        _db.Tokens.Add(tokenRecord);
        await _db.SaveChangesAsync();

        // 6 arguments (Success)
        return new LoginResult(accessToken, refreshToken, refreshTokenId, user.Username, null, 200);
    }

    public async Task<(bool Success, string? ErrorMessage)> RegisterAsync(string username, string email, string password)
    {
        // Check if user exists
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null) return (false, "Email is already registered.");

        // Hash the password
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        var user = new User
        {
            Username = username,
            Email = email,
            Password = passwordHash,
            Role = "user"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return (true, null);
    }

    private string GenerateToken(User user, string secretKey, int expiryMinutes)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("id", user.Id.ToString()),
            new Claim("role", user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<(bool Success, string? ErrorMessage)> InitiateRegistrationAsync(string username, string email, string password)
    {
        var existingUser = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser != null) return (false, "Email is already registered.");

        // Hash the password
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        // Generate 6-digit OTP
        string otp = new Random().Next(100000, 999999).ToString();

        // Store in memory for 5 minutes (300 seconds)
        var userData = new UnverifiedUser { Username = username, Email = email, HashedPassword = passwordHash, Otp = otp };
        _cache.Set($"OTP_{otp}", userData, TimeSpan.FromMinutes(5));

        // --- EMAIL SENDING WOULD GO HERE ---
        // For testing, we just print it to the console
        //Console.WriteLine($"\n==========================================");
        //Console.WriteLine($"EMAIL SENT TO {email}: Your OTP is {otp}");
        //Console.WriteLine($"==========================================\n");
        await _emailService.SendOtpEmailAsync(email, username, otp);

        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> VerifyEmailAsync(string otp)
    {
        // Try to get the user from the cache
        if (!_cache.TryGetValue($"OTP_{otp}", out UnverifiedUser? userData) || userData == null)
        {
            return (false, "Invalid or expired token");
        }

        // Create the user in the database
        var user = new User
        {
            Username = userData.Username,
            Email = userData.Email,
            Password = userData.HashedPassword,
            Role = "user"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Remove from cache so it can't be used again
        _cache.Remove($"OTP_{otp}");

        return (true, null);
    }
        public async Task<LoginResult> RefreshTokenAsync(string refreshTokenId, string refreshTokenString)
    {
        // 1. Check if the ID exists in the DB
        var storedToken = await _db.Tokens.FirstOrDefaultAsync(t => t.TokenId == refreshTokenId);
        if (storedToken == null) 
            return new LoginResult(null, null, null, null, "Invalid Access!!!", 403);

        // 2. Verify the Refresh Token string
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config["Jwt:RefreshKey"]!);
        
        try
        {
            var principal = tokenHandler.ValidateToken(refreshTokenString, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            // 3. Extract Claims directly from the JWT payload (bypasses .NET claim mapping bugs)
            var jwtToken = (JwtSecurityToken)validatedToken;
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
            var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "role")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId) || string.IsNullOrEmpty(roleClaim))
                return new LoginResult(null, null, null, null, "Invalid payload ID.", 400);

            // 4. Generate new tokens
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return new LoginResult(null, null, null, null, "User not found", 404);

            string newRefreshTokenId = Guid.NewGuid().ToString();
            string newAccessToken = GenerateToken(user, _config["Jwt:AccessKey"]!, 15);
            string newRefreshToken = GenerateToken(user, _config["Jwt:RefreshKey"]!, 5 * 24 * 60);

            // 5. Delete old token, insert new token
            _db.Tokens.Remove(storedToken);
            _db.Tokens.Add(new Token { UserId = userId, TokenId = newRefreshTokenId, Type = "session" });
            await _db.SaveChangesAsync();

            // 6. Return the new tokens
            return new LoginResult(newAccessToken, newRefreshToken, newRefreshTokenId, user.Username, null, 200);
        }
        catch (Exception ex)
        {
            return new LoginResult(null, null, null, null, $"Invalid refresh token: {ex.Message}", 401);
        }
    }

}

// Helper class to hold the data in memory
public class UnverifiedUser
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashedPassword { get; set; } = string.Empty;
    public string Otp { get; set; } = string.Empty;
}
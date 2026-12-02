using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using oocak_aspnet.Data;
using oocak_aspnet.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace oocak_aspnet.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        // 1. Find the user
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return new LoginResult(null, null, null, "User not found", 404);

        // 2. Check password (using BCrypt)
        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            return new LoginResult(null, null, null, "Invalid password", 401);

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

        return new LoginResult(accessToken, refreshTokenId, user.Username, null, 200);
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
}
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;
using oocak_aspnet.DTOs;

namespace oocak_aspnet.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<UserProfileDto?> GetUserProfileAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return null;

        return new UserProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ProfilePicture = null // Will be filled when we build OAuth
        };
    }

    public async Task<User> CreateUserAsync(string username, string email, string? password)
    {
        var user = new User
        {
            Username = username,
            Email = email,
            Password = password, // Will hash this later
            Role = "user"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> UpdateUserNameAsync(int userId, string newName)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return false;

        user.Username = newName;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }
}
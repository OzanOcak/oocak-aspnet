using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<User> Users, int TotalCount)> GetAllUsersAsync(string? search, int page, int limit)
    {
        var query = _db.Users.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(u => u.Username.Contains(search) || u.Email.Contains(search));
        }

        var totalUsers = await query.CountAsync();

        var users = await query
            .OrderBy(u => u.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync();

        return (users, totalUsers);
    }

    public async Task<int> CountUsersAsync()
    {
        return await _db.Users.CountAsync();
    }

    public async Task<(bool Success, string? Error)> UpdateUserRoleAsync(int userId, string newRole)
    {
        if (newRole != "user" && newRole != "admin" && newRole != "editor")
        {
            return (false, "Invalid role");
        }

        var user = await _db.Users.FindAsync(userId);
        if (user == null) 
        {
            return (false, "User not found");
        }

        user.Role = newRole;
        await _db.SaveChangesAsync();
        
        return (true, null);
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
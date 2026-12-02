using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /api/admin/users
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] string? search = null, [FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        var query = _db.Users.AsQueryable();

        // Apply search filter if provided
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(u => u.Username.Contains(search) || u.Email.Contains(search));
        }

        // Get total count before pagination
        var totalUsers = await query.CountAsync();

        // Apply pagination
        var users = await query
            .OrderBy(u => u.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync();

        return Ok(new 
        { 
            totalUsers, 
            page, 
            limit, 
            users 
        });
    }

    // GET: /api/admin/users/count
    [HttpGet("users/count")]
    public async Task<IActionResult> CountUsers()
    {
        var totalUsers = await _db.Users.CountAsync();
        return Ok(new { totalUsers });
    }

    // DELETE: /api/admin/{userId}
    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found" });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "User deleted successfully" });
    }

    // PATCH: /api/admin/{userId}/role
    [HttpPatch("{userId}/role")]
    public async Task<IActionResult> UpdateUserRole(int userId, [FromBody] UpdateRoleDto dto)
    {
        // Validate the role (matching your updateRole service logic)
        if (dto.NewRole != "user" && dto.NewRole != "admin" && dto.NewRole != "editor")
        {
            return BadRequest(new { message = "Invalid role" });
        }

        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found" });

        user.Role = dto.NewRole;
        await _db.SaveChangesAsync();

        return Ok(new { message = "User role updated successfully" });
    }


}

public class UpdateRoleDto
{
    public string NewRole { get; set; } = string.Empty;
}
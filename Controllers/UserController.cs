using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserController(AppDbContext db)
    {
        _db = db;
    }

    // POST: /api/users (Temporary route to create a user without auth)
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            Password = dto.Password, // Plain text for now, we'll hash it when we add auth
            Role = "user"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { user });
    }

    // GET: /api/users/{userId}
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUser(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found" });

        return Ok(new { user });
    }

    // PATCH: /api/users/{userId}/name
    [HttpPatch("{userId}/name")]
    public async Task<IActionResult> UpdateUserName(int userId, [FromBody] UpdateNameDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found" });

        user.Username = dto.NewName;
        await _db.SaveChangesAsync();

        return Ok(new { message = "User name updated successfully" });
    }

    // DELETE: /api/users/{userId}
    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound(new { message = "User not found" });

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "User deleted successfully" });
    }
}

// DTOs
public class CreateUserDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
}

public class UpdateNameDto
{
    public string NewName { get; set; } = string.Empty;
}
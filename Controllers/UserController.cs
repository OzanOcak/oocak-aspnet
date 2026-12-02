using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.DTOs;
using oocak_aspnet.Services;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    // Inject the Service, not the DbContext!
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // POST: /api/users (Temporary route to create a user without auth)
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var user = await _userService.CreateUserAsync(dto.Username, dto.Email, dto.Password);

        return StatusCode(201, new { user });
    }

    // GET: /api/users/{userId}
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUser(int userId)
    {
        var user = await _userService.GetUserProfileAsync(userId);
        if (user == null) return NotFound(new { message = "User not found" });

        return Ok(new { profile = user });
    }
    
    // PATCH: /api/users/{userId}/name
    [HttpPatch("{userId}/name")]
    public async Task<IActionResult> UpdateUserName(int userId, [FromBody] UpdateNameDto dto)
    {
         var success = await _userService.UpdateUserNameAsync(userId, dto.NewName);
        if (!success) return NotFound(new { message = "User not found" });

        return Ok(new { message = "User name updated successfully" });
    }

    // DELETE: /api/users/{userId}
    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var success = await _userService.DeleteUserAsync(userId);
        if (!success) return NotFound(new { message = "User not found" });

        return Ok(new { message = "User deleted successfully" });
    }

    
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.Services;
using oocak_aspnet.DTOs;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api")]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: /api/profile
    [HttpGet("profile")]
    [Authorize] // Requires the Bearer token
    public async Task<IActionResult> GetProfile()
    {
        // Extract the user ID from the JWT token
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new { message = "Invalid token payload." });
        }

        // Fetch the profile
        var profile = await _userService.GetUserProfileAsync(userId);
        
        if (profile == null) 
            return NotFound(new { message = "Profile not found." });

        // Return exactly what the frontend expects
        return Ok(new { profile = profile });
    }

    // PATCH: /api/profile/{userId}/name
    [HttpPatch("profile/{userId}/name")]
    [Authorize(Policy = "edit_self_user_name")]
    public async Task<IActionResult> UpdateName(int userId, [FromBody] UpdateNameDto dto)
    {
        var success = await _userService.UpdateUserNameAsync(userId, dto.NewName);
        
        if (!success) 
            return BadRequest(new { message = "User not found or name is empty" });

        return Ok(new { message = "User name updated successfully" });
    }

    // DELETE: /api/profile/{userId}
    [HttpDelete("profile/{userId}")]
    [Authorize(Policy = "delete_self_user")]
    public async Task<IActionResult> DeleteSelf(int userId)
    {
        var success = await _userService.DeleteUserAsync(userId);
        if (!success) 
            return NotFound(new { message = "User not found" });

        return Ok(new { message = "User deleted successfully" });
    }
}
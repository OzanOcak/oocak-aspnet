using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.Services;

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
}
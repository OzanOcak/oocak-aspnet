using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.DTOs;
using oocak_aspnet.Services;
using Microsoft.AspNetCore.Authorization;


namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    // GET: /api/admin/users
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] string? search = null, [FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        var (users, totalUsers) = await _adminService.GetAllUsersAsync(search, page, limit);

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
        var totalUsers = await _adminService.CountUsersAsync();
        return Ok(new { totalUsers });
    }

    // DELETE: /api/admin/{userId}
    [HttpDelete("{userId}")]
    [Authorize(Policy = "delete_user")] // <-- Requires admin
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var success = await _adminService.DeleteUserAsync(userId);
        if (!success) 
            return NotFound(new { message = "User not found" });

        return Ok(new { message = "User deleted successfully" });
    }

    // PATCH: /api/admin/{userId}/role
    [HttpPatch("{userId}/role")]
    public async Task<IActionResult> UpdateUserRole(int userId, [FromBody] UpdateRoleDto dto)
    {
        var (success, error) = await _adminService.UpdateUserRoleAsync(userId, dto.NewRole);
        
        if (error != null)
            return BadRequest(new { message = error });

        return Ok(new { message = "User role updated successfully" });
    }


}

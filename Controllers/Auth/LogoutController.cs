using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;

namespace oocak_aspnet.Controllers.Auth;

[ApiController]
[Route("api/auth")]
public class LogoutController : ControllerBase
{
    private readonly AppDbContext _db;

    public LogoutController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        // Get the custom header sent by the frontend
        var refreshTokenId = Request.Headers["Refresh-Token-ID"].ToString();

        if (string.IsNullOrEmpty(refreshTokenId))
        {
            return BadRequest(new { message = "Refresh token ID is required" });
        }

        // Find the token in the database
        var token = await _db.Tokens.FirstOrDefaultAsync(t => t.TokenId == refreshTokenId);
        
        if (token == null)
        {
            // Matches your Node.js 204 response
            return StatusCode(204, new { message = "No token found to delete" });
        }

        // Delete it
        _db.Tokens.Remove(token);
        await _db.SaveChangesAsync();

        // In .NET, to clear a cookie you use DeleteCookie. 
        // Assuming you eventually add cookies, it would look like this:
        Response.Cookies.Delete("refreshToken");

        return Ok(new { message = "Logged out successfully" });
    }
}
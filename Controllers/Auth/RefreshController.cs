using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.Services;

namespace oocak_aspnet.Controllers.Auth;

[ApiController]
[Route("api")]
public class RefreshController : ControllerBase
{
    private readonly IAuthService _authService;

    public RefreshController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        // 1. Get the ID from headers
        var refreshTokenId = Request.Headers["Refresh-Token-ID"].ToString();
        if (string.IsNullOrEmpty(refreshTokenId))
            return BadRequest(new { message = "Error!!!" });

        // 2. Get the token from the cookie
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { message = "Refresh token not found." });

        // 3. Call the service
        var result = await _authService.RefreshTokenAsync(refreshTokenId, refreshToken);

        if (result.ErrorMessage != null)
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });

        // 4. Set the new headers
        Response.Headers.Append("Authorization", $"Bearer {result.AccessToken}");
        Response.Headers.Append("Refresh-Token-ID", result.RefreshTokenId);

        // 5. Set the new cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false, 
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(5)
        };
        Response.Cookies.Append("refreshToken", result.RefreshToken!, cookieOptions);

        return Ok(new { message = "Tokens refreshed successfully", refreshTokenId = result.RefreshTokenId  });
    }
}
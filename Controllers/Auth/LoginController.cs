using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.DTOs;
using oocak_aspnet.Services;
using Microsoft.AspNetCore.RateLimiting;


namespace oocak_aspnet.Controllers.Auth;

[ApiController]
[Route("api")]
public class LoginController : ControllerBase
{
    private readonly IAuthService _authService;

    public LoginController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]

    [EnableRateLimiting("IpLimit")] // Middleware in Extention
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto.Email, dto.Password);

        if (result.ErrorMessage != null)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        // Set the custom headers EXACTLY like Express
        Response.Headers.Append("Authorization", $"Bearer {result.AccessToken}");
        Response.Headers.Append("Refresh-Token-ID", result.RefreshTokenId);

        // Set the Refresh Token Cookie (matches Express: httpOnly, secure, maxAge)
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // Set to true in production (requires HTTPS)
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(5)
        };
        Response.Cookies.Append("refreshToken", result.RefreshToken!, cookieOptions);


        // Return the username
        return Ok(new { username = result.Username });
    }

}
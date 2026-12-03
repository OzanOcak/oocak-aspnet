using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.DTOs;
using oocak_aspnet.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace oocak_aspnet.Controllers.Auth;

[ApiController]
[Route("api")]
public class RegisterController : ControllerBase
{
    private readonly IAuthService _authService;

    public RegisterController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: /api/signup
    [HttpPost("signup")]
    [EnableRateLimiting("IpLimit")] 
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var (success, errorMessage) = await _authService.InitiateRegistrationAsync(dto.Username, dto.Email, dto.Password);

        if (!success) return BadRequest(new { message = errorMessage });

        return StatusCode(201, new { message = "User registered. Please check your email to verify your account." });
    }

    // POST: /api/verify-email
    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto)
    {
        var (success, errorMessage) = await _authService.VerifyEmailAsync(dto.Otp);

        if (!success) return BadRequest(new { message = errorMessage });

        return Ok(new { message = "done" });
    }
}
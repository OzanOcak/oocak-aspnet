using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using oocak_aspnet.Services;

namespace oocak_aspnet.Controllers.Auth;

[ApiController]
[Route("api")]
public class OAuthController : ControllerBase
{
    private readonly IOAuthService _oauthService;

    public OAuthController(IOAuthService oauthService)
    {
        _oauthService = oauthService;
    }

    [HttpGet("oauth/url")]
    [EnableRateLimiting("IpLimit")]
    public async Task<IActionResult> GetOAuthUrl([FromQuery] string code_challenge, [FromQuery] string code_verifier)
    {
        if (string.IsNullOrEmpty(code_challenge) || string.IsNullOrEmpty(code_verifier))
            return BadRequest(new { error = "Invalid code challenge or code verifier" });

        var url = await _oauthService.GetGoogleOAuthUrlAsync(code_challenge, code_verifier);
        
        var state = new Uri(url).Query.Split('&').FirstOrDefault(q => q.StartsWith("state="))?.Split('=')[1];
        
        Response.Cookies.Append("oauth_state", state!, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // Production should be true
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromMinutes(5)
        });

        return Ok(new { url, state });
    }

    [HttpGet("oauth/callback")]
    public async Task<IActionResult> OAuthCallback([FromQuery] string? code, [FromQuery] string? state, [FromQuery] string? error)
    {
        // 1. Validate the state cookie (Security Fix)
        var cookieState = Request.Cookies["oauth_state"];

        if (string.IsNullOrEmpty(state) || string.IsNullOrEmpty(cookieState) || state != cookieState)
        {
            Response.Cookies.Delete("oauth_state");
            return Redirect("http://localhost:5173/error?message=Invalid%20OAuth%20state");
        }

        Response.Cookies.Delete("oauth_state");

        if (error != null) return Redirect("http://localhost:5173");
        if (string.IsNullOrEmpty(code)) return Redirect("http://localhost:5173/error?message=Invalid%20code");

        try
        {
            var result = await _oauthService.HandleGoogleCallbackAsync(code, state);

            Response.Cookies.Append("accessToken", result.AccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false, 
                SameSite = SameSiteMode.Strict,
                MaxAge = TimeSpan.FromSeconds(30),
                Path = "/"
            });

            // 2. Pass the xyz parameter! (Frontend Fix)
            return Redirect($"http://localhost:5173/username?xyz={Uri.EscapeDataString(result.Name)}");
        }
        catch (Exception ex)
        {
            return Redirect($"http://localhost:5173/error?message={Uri.EscapeDataString(ex.Message)}");
        }
    }

    [HttpPost("oauth/ologin")]
    [EnableRateLimiting("IpLimit")]
    public async Task<IActionResult> LoginOAuth()
    {
        var accessTokenFromCookie = Request.Cookies["accessToken"];
        if (string.IsNullOrEmpty(accessTokenFromCookie))
            return Unauthorized(new { message = "Invalid or missing access token" });

        var (accessToken, refreshToken, refreshTokenId, username, error) = await _oauthService.LoginOAuthAsync(accessTokenFromCookie);

        if (error != null) return StatusCode(500, new { message = error });

        Response.Headers.Append("Authorization", $"Bearer {accessToken}");
        Response.Headers.Append("Refresh-Token-ID", refreshTokenId);

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(5)
        };
        Response.Cookies.Append("refreshToken", refreshToken!, cookieOptions);

        return Ok(new { username });
    }
}
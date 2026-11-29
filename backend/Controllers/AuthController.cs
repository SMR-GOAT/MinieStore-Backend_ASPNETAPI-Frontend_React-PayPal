using Microsoft.AspNetCore.Mvc;
using MiniStore.Api.DTOs;
using MiniStore.Api.Services;

namespace MiniStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        SetRefreshTokenCookie(result.RefreshToken!);
        return Ok(result.Data);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.Success)
            return Unauthorized(new { message = result.Message });

        SetRefreshTokenCookie(result.RefreshToken!);
        return Ok(result.Data);
    }

    [HttpGet("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { message = "رمز التحديث مفقود" });

        var result = await _authService.RefreshTokenAsync(refreshToken);
        if (!result.Success)
            return Forbid(); // 403 Forbidden ليتفاعل معه Axios Interceptor

        SetRefreshTokenCookie(result.NewRefreshToken!);
        return Ok(new { accessToken = result.NewAccessToken });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (!string.IsNullOrEmpty(refreshToken))
        {
            await _authService.RevokeTokenAsync(refreshToken);
            Response.Cookies.Delete("refreshToken");
        }

        return Ok(new { message = "تم تسجيل الخروج بنجاح" });
    }

    private void SetRefreshTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(7),
            Secure = false,               // للتطوير المحلي، وعند النشر مع HTTPS تتحول تلقائياً إلى true
            SameSite = SameSiteMode.Lax,
            IsEssential = true
        };

        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}
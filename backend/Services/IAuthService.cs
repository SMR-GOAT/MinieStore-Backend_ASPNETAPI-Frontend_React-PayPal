using MiniStore.Api.DTOs;

namespace MiniStore.Api.Services;

public interface IAuthService
{
    Task<(bool Success, string Message, AuthResponseDto? Data, string? RefreshToken)> RegisterAsync(RegisterRequestDto dto);
    Task<(bool Success, string Message, AuthResponseDto? Data, string? RefreshToken)> LoginAsync(LoginRequestDto dto);
    Task<(bool Success, string Message, string? NewAccessToken, string? NewRefreshToken)> RefreshTokenAsync(string oldRefreshToken);
    Task<bool> RevokeTokenAsync(string refreshToken);
}
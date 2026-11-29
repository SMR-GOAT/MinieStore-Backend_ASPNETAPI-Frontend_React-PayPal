namespace MiniStore.Api.DTOs;

public record RegisterRequestDto(string FullName, string Email, string Password);

public record LoginRequestDto(string Email, string Password);

public record AuthResponseDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    string AccessToken
);
using AuthService.Application.DTOs;

namespace AuthService.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(UserLoginDto loginDto);
    Task<AuthResponseDto?> RegisterAsync(UserRegisterDto registerDto);
}
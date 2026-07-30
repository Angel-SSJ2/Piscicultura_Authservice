using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using System.Security.Authentication;

namespace AuthService.Application.Services;

public class AuthenticationService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IJwtProvider _jwtProvider;

    public AuthenticationService(IAuthRepository authRepository, IJwtProvider jwtProvider)
    {
        _authRepository = authRepository;
        _jwtProvider = jwtProvider;
    }

    public async Task<AuthResponseDto?> LoginAsync(UserLoginDto loginDto)
    {
        var user = await _authRepository.GetUserByEmailAsync(loginDto.Correo);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Contrasena, user.Contrasena))
        {
            throw new InvalidCredentialException("Credenciales inválidas");
        }
        
        if (!user.Estado)
        {
            throw new UnauthorizedAccessException("Usuario inactivo");
        }

        var token = _jwtProvider.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Id = user.Id,
            Nombre = user.Nombre,
            Apellido = user.Apellido,
            Correo = user.Correo,
            Rol = user.Rol
        };
    }

    public async Task<AuthResponseDto?> RegisterAsync(UserRegisterDto registerDto)
    {
        if (await _authRepository.UserExistsAsync(registerDto.Correo))
        {
            throw new InvalidOperationException("El correo ya está registrado");
        }

        var user = new User
        {
            Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
            Nombre = registerDto.Nombre,
            Apellido = registerDto.Apellido,
            Correo = registerDto.Correo,
            Contrasena = BCrypt.Net.BCrypt.HashPassword(registerDto.Contrasena),
            Rol = string.IsNullOrEmpty(registerDto.Rol) ? "usuario" : registerDto.Rol,
            Telefono = registerDto.Telefono,
            Estado = true
        };

        await _authRepository.CreateUserAsync(user);

        var token = _jwtProvider.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Id = user.Id,
            Nombre = user.Nombre,
            Apellido = user.Apellido,
            Correo = user.Correo,
            Rol = user.Rol
        };
    }
}
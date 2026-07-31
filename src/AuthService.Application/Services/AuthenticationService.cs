using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using System.Security.Authentication;
using System.Linq;
using System;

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

    private string GenerateUniqueCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 8)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    public async Task<AuthResponseDto?> LoginAsync(UserLoginDto loginDto)
    {
        if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.Correo))
        {
            throw new ArgumentException("El correo electrónico es obligatorio.");
        }

        var user = await _authRepository.GetUserByEmailAsync(loginDto.Correo);

        if (user == null)
        {
            throw new InvalidCredentialException("Credenciales inválidas: El correo no se encuentra registrado.");
        }

        bool isPasswordValid = false;
        try
        {
            if (!string.IsNullOrEmpty(user.Contrasena) && !string.IsNullOrEmpty(loginDto.Contrasena))
            {
                isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Contrasena, user.Contrasena);
            }
        }
        catch
        {
            isPasswordValid = false;
        }

        if (!isPasswordValid)
        {
            throw new InvalidCredentialException("Credenciales inválidas: Contraseña incorrecta.");
        }
        
        if (user.Estado.HasValue && !user.Estado.Value)
        {
            throw new UnauthorizedAccessException("Usuario inactivo");
        }

        var role = (user.Rol ?? "worker").ToLower();

        if (role == "worker")
        {
            if (string.IsNullOrEmpty(loginDto.UniqueCode))
            {
                throw new ArgumentException("El código único del jefe es obligatorio.");
            }
            if (user.UniqueCode != loginDto.UniqueCode)
            {
                throw new InvalidCredentialException("Código único inválido.");
            }
        }

        string? bossId = null;
        if (role == "worker" && !string.IsNullOrEmpty(user.UniqueCode))
        {
            var boss = await _authRepository.GetBossByUniqueCodeAsync(user.UniqueCode);
            bossId = boss?.Id;
        }
        else if (role == "boss")
        {
            bossId = user.Id;
        }

        var token = _jwtProvider.GenerateToken(user, bossId);

        return new AuthResponseDto
        {
            Token = token,
            Id = user.Id ?? string.Empty,
            Nombre = user.Nombre ?? string.Empty,
            Apellido = user.Apellido ?? string.Empty,
            Correo = user.Correo ?? string.Empty,
            Rol = user.Rol ?? string.Empty,
            UniqueCode = user.UniqueCode
        };
    }

    public async Task<AuthResponseDto?> RegisterAsync(UserRegisterDto registerDto)
    {
        var role = registerDto.Rol?.ToLower() ?? "worker";
        if (role != "admin" && role != "boss" && role != "worker")
        {
            throw new ArgumentException("El rol debe ser 'admin', 'boss' o 'worker'");
        }

        if (await _authRepository.UserExistsAsync(registerDto.Correo))
        {
            throw new InvalidOperationException("El correo ya está registrado");
        }

        string? uniqueCode = registerDto.UniqueCode;

        if (role == "worker")
        {
            if (string.IsNullOrEmpty(uniqueCode))
            {
                throw new ArgumentException("El código único del jefe es obligatorio para trabajadores.");
            }
            var boss = await _authRepository.GetBossByUniqueCodeAsync(uniqueCode);
            if (boss == null)
            {
                throw new InvalidOperationException("El código único del jefe no es válido.");
            }
        }
        else if (role == "boss")
        {
            if (string.IsNullOrEmpty(uniqueCode))
            {
                uniqueCode = GenerateUniqueCode();
                while (await _authRepository.GetBossByUniqueCodeAsync(uniqueCode) != null)
                {
                    uniqueCode = GenerateUniqueCode();
                }
            }
        }
        else
        {
            uniqueCode = null;
        }

        var user = new User
        {
            Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString(),
            Nombre = registerDto.Nombre,
            Apellido = registerDto.Apellido,
            Correo = registerDto.Correo,
            Contrasena = BCrypt.Net.BCrypt.HashPassword(registerDto.Contrasena),
            Rol = role,
            Telefono = registerDto.Telefono,
            Estado = true,
            UniqueCode = uniqueCode
        };

        await _authRepository.CreateUserAsync(user);

        string? bossId = null;
        if (role == "worker" && !string.IsNullOrEmpty(user.UniqueCode))
        {
            var boss = await _authRepository.GetBossByUniqueCodeAsync(user.UniqueCode);
            bossId = boss?.Id;
        }
        else if (role == "boss")
        {
            bossId = user.Id;
        }

        var token = _jwtProvider.GenerateToken(user, bossId);

        return new AuthResponseDto
        {
            Token = token,
            Id = user.Id,
            Nombre = user.Nombre,
            Apellido = user.Apellido,
            Correo = user.Correo,
            Rol = user.Rol ?? string.Empty,
            UniqueCode = user.UniqueCode
        };
    }
}
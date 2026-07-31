namespace AuthService.Application.DTOs;

public class UserLoginDto
{
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string? UniqueCode { get; set; }
}
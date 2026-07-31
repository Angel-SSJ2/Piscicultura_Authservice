namespace AuthService.Application.DTOs;

public class UserRegisterDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? UniqueCode { get; set; }
}
namespace AuthService.Domain.Entities;

public class User
{
    public string Id { get; set; } = string.Empty;
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Correo { get; set; }
    public string? Contrasena { get; set; }
    public string? Rol { get; set; }
    public string? Telefono { get; set; }
    public bool? Estado { get; set; } = true;
    public string? UniqueCode { get; set; }
}
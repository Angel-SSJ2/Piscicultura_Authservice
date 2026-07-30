using AuthService.Domain.Entities;
using MongoDB.Bson;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Persistence.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!await context.Users.AnyAsync(u => u.Correo == "admin@piscicultura.com"))
        {
            var adminUser = new User
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Nombre = "Admin",
                Apellido = "Sistema",
                Correo = "admin@piscicultura.com",
                Contrasena = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Rol = "admin",
                Telefono = "123456789",
                Estado = true
            };
            
            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }
    }
}
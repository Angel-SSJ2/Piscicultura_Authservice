using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Persistence.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly ApplicationDbContext _context;

    public AuthRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        var lower = email.Trim().ToLower();
        return await _context.Users.FirstOrDefaultAsync(u => u.Correo != null && u.Correo.ToLower() == lower);
    }

    public async Task<User?> GetBossByUniqueCodeAsync(string uniqueCode)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Rol == "boss" && u.UniqueCode == uniqueCode);
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task CreateUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Correo == email);
    }
}
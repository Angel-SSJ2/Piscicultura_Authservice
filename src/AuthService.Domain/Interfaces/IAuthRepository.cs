using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IAuthRepository
{
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> GetBossByUniqueCodeAsync(string uniqueCode);
    Task<User?> GetUserByIdAsync(string id);
    Task CreateUserAsync(User user);
    Task<bool> UserExistsAsync(string email);
}
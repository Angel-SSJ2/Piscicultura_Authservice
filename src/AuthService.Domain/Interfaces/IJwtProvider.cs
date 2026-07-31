using AuthService.Domain.Entities;

namespace AuthService.Domain.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user, string? bossId = null);
}
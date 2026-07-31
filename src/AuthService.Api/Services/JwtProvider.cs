using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Api.Services;

public class JwtProvider : IJwtProvider
{
    public string GenerateToken(User user, string? bossId = null)
    {
        var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "MiSuperSecretoClient123_SecureKey";
        var key = Encoding.ASCII.GetBytes(secretKey);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id ?? string.Empty),
            new Claim(ClaimTypes.Email, user.Correo ?? string.Empty),
            new Claim(ClaimTypes.Role, user.Rol ?? string.Empty),
            new Claim("uid", user.Id ?? string.Empty),
            new Claim("role", user.Rol ?? string.Empty)
        };

        if (!string.IsNullOrEmpty(user.UniqueCode))
        {
            claims.Add(new Claim("uniqueCode", user.UniqueCode));
        }

        if (!string.IsNullOrEmpty(bossId))
        {
            claims.Add(new Claim("bossId", bossId));
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
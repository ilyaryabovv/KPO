using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FitnessCenter.Api.Dto.Auth;
using FitnessCenter.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace FitnessCenter.Api.Infrastructure;

public sealed class JwtTokenService(IConfiguration configuration)
{
    public const string TrainerIdClaim = "trainer_id";

    public AuthResponse Create(UserProfile user)
    {
        var keyText = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not set.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
        };
        if (!string.IsNullOrEmpty(user.TrainerId))
        {
            claims.Add(new Claim(TrainerIdClaim, user.TrainerId));
        }

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: credentials);

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user.Id,
            user.Name,
            user.Email,
            user.Role,
            user.TrainerId);
    }
}

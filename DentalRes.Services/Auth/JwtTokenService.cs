using System.Security.Claims;
using System.Text;
using DentalRes.Model.Configuration;
using DentalRes.Services.Database;
using DentalRes.Services.Interfaces;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DentalRes.Services.Auth;

/// <summary>
/// Issues HMAC-SHA256 signed tokens. Each token gets a unique id (jti), which makes it possible
/// to revoke a single token on logout.
/// </summary>
public class JwtTokenService(JwtSettings settings) : ITokenService
{
    public const string SigningAlgorithm = SecurityAlgorithms.HmacSha256;

    private readonly SigningCredentials _signingCredentials = new(CreateSigningKey(settings), SigningAlgorithm);
    private readonly JsonWebTokenHandler _handler = new();

    public (string Token, DateTime ExpiresAt) CreateToken(User user)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(settings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username)
        };
        claims.AddRange(user.UserRoles.Select(ur => new Claim("role", ur.Role.Name)));

        var token = _handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            SigningCredentials = _signingCredentials
        });

        return (token, expiresAt);
    }

    /// <summary>The same key is used to sign tokens here and to validate them in the API.</summary>
    public static SymmetricSecurityKey CreateSigningKey(JwtSettings settings) =>
        new(Encoding.UTF8.GetBytes(settings.Key));
}

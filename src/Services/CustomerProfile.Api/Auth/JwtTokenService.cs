using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CustomerProfile.Api.Auth;

public class JwtTokenService(IConfiguration configuration)
{
    private const int TokenLifetimeMinutes = 60;
    private readonly string _issuer = configuration["Jwt:Issuer"]!;
    private readonly string _audience = configuration["Jwt:Audience"]!;
    private readonly SymmetricSecurityKey _signingKey = new(
        Encoding.UTF8.GetBytes(configuration["Jwt:SigningKey"]!));

    public (string AccessToken, DateTime ExpiresAt) CreateToken(string username)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(TokenLifetimeMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, username)
        };
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}

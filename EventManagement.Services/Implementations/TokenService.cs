using EventManagement.Data.Entities;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Settings;
using EventManagement.Shared.Dtos;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventManagement.Services.Implementations;

public class TokenService(IOptions<JwtSettings> jwtOptions) : ITokenService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public AuthTokenResult CreateToken(ApplicationUser user, IList<string> roles)
    {
        var descriptor = CreateDescriptor(user, roles);

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(descriptor);

        return new AuthTokenResult
        {
            Token = handler.WriteToken(token),
            ExpiresAt = token.ValidTo
        };
    }

    // Claims are the facts the token carries about the user.
    // Each role gets its own Role claim, so User.IsInRole("Admin") works on the API side.
    internal static List<Claim> BuildClaims(ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        return claims;
    }
    private SigningCredentials CreateSigningCredentials()
    {
        if (string.IsNullOrWhiteSpace(_jwt.Key))
        {
            throw new InvalidOperationException("Jwt:Key is not configured.");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }
    private SecurityTokenDescriptor CreateDescriptor(ApplicationUser user, IList<string> roles)
    {
        return new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(BuildClaims(user, roles)),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiresMinutes),
            SigningCredentials = CreateSigningCredentials()
        };
    }

}
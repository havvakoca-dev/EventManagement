using System.Security.Claims;
using EventManagement.Data.Entities;

namespace EventManagement.Services.Implementations;

public class TokenService
{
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
}
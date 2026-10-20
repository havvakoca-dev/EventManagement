using EventManagement.Data.Entities;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Interfaces;

// Creates signed JWTs for authenticated users.
public interface ITokenService
{
    AuthTokenResult CreateToken(ApplicationUser user, IList<string> roles);
}
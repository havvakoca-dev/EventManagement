using EventManagement.Data.Entities;
using EventManagement.Services.Interfaces;
using EventManagement.Services.Results;
using EventManagement.Shared.Dtos;
using Microsoft.AspNetCore.Identity;

namespace EventManagement.Services.Implementations;

public class AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService) : IAuthService
{
    public async Task<AuthResult> RegisterAsync(CreateAccountRequest request)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
        {
            return new AuthResult { Status = AuthStatus.EmailAlreadyInUse };
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return new AuthResult
            {
                Status = AuthStatus.ValidationFailed,
                Errors = createResult.Errors.Select(e => e.Description).ToList()
            };
        }

        var roleResult = await userManager.AddToRoleAsync(user, "Participant");
        if (!roleResult.Succeeded)
        {
            // Roll back the user so we don't leave an account without a role.
            await userManager.DeleteAsync(user);

            return new AuthResult
            {
                Status = AuthStatus.ValidationFailed,
                Errors = roleResult.Errors.Select(e => e.Description).ToList()
            };
        }
        return new AuthResult { Status = AuthStatus.Success };
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !user.IsActive)
        {
            return new AuthResult { Status = AuthStatus.InvalidCredentials };
        }

        var passwordOk = await userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordOk)
        {
            return new AuthResult { Status = AuthStatus.InvalidCredentials };
        }

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return new AuthResult
        {
            Status = AuthStatus.Success,
            Token = token
        };
    }
}
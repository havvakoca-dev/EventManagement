using EventManagement.Services.Results;
using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(CreateAccountRequest request);
    Task<AuthResult> LoginAsync(LoginRequest request);
    Task<UserProfileDto?> GetProfileAsync(string userId);
    Task<AuthResult> ChangePasswordAsync(string userId, ChangePasswordRequest request);
}
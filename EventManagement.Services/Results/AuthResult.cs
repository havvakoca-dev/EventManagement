using EventManagement.Shared.Dtos;

namespace EventManagement.Services.Results;

public class AuthResult
{
    public AuthStatus Status { get; init; }

    // Only filled when login succeeds.
    public AuthTokenResult? Token { get; init; }

    // Only filled when Status is ValidationFailed (Identity's error messages).
    public IReadOnlyList<string> Errors { get; init; } = [];
}
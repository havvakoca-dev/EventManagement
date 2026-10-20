namespace EventManagement.Shared.Dtos;

// Output model for a successful login/register: the JWT and when it expires.
public class AuthTokenResult
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
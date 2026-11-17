using Microsoft.JSInterop;
using System.Text.Json;

namespace EventManagement.Client.Auth;

// Keeps the login state in one place and tells components when it changes.
public class AuthStateService(IJSRuntime js)
{
    // Must match the key used by AuthTokenHandler.
    private const string TokenKey = "authToken";

    public bool IsLoggedIn { get; private set; }

    // Components subscribe to this to re-render after a login or logout.
    public event Action? OnChange;
    public IReadOnlyList<string> Roles { get; private set; } = [];

    public bool IsInRole(string role) => Roles.Contains(role);

    // Reads the stored token once, when the app starts.

    public async Task InitializeAsync()
    {
        var token = await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);

        if (!string.IsNullOrEmpty(token) && IsExpired(token))
        {
            // Remove the stale token so it is not sent with later requests.
            await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            token = null;
        }

        IsLoggedIn = !string.IsNullOrEmpty(token);
        Roles = IsLoggedIn ? ReadRoles(token!) : [];
        OnChange?.Invoke();
    }
    public async Task LoginAsync(string token)
    {
        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
        IsLoggedIn = true;
        Roles = ReadRoles(token);
        OnChange?.Invoke();
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        IsLoggedIn = false;
        Roles = [];
        OnChange?.Invoke();
    }
    // Decodes the payload (the middle part) of a JWT and parses it as JSON.
    // A JWT has three parts separated by dots: header.payload.signature.
    // The payload is Base64Url encoded, so it is converted to standard Base64 and padded first.
    // Returns null when the token is not in the expected shape or the payload is not valid JSON.
    // The signature is NOT checked here. The API validates it; the client only reads claims
    // to decide what the UI shows.
    // The caller owns the returned document and should dispose it (using var).
    private static JsonDocument? ReadPayload(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return null;

            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            return JsonDocument.Parse(Convert.FromBase64String(payload));
        }
        catch
        {
            return null;
        }
    }
  

    private static bool IsExpired(string token)
    {
        using var doc = ReadPayload(token);
        if (doc is null || !doc.RootElement.TryGetProperty("exp", out var exp)) return true;

        return DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()) <= DateTimeOffset.UtcNow;
    }

    private static List<string> ReadRoles(string token)
    {
        var roles = new List<string>();
        using var doc = ReadPayload(token);
        if (doc is null || !doc.RootElement.TryGetProperty("role", out var element)) return roles;

        if (element.ValueKind == JsonValueKind.Array)
            roles.AddRange(element.EnumerateArray().Select(e => e.GetString() ?? string.Empty));
        else if (element.ValueKind == JsonValueKind.String)
            roles.Add(element.GetString() ?? string.Empty);

        return roles;
    }
}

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

    // Reads the stored token once, when the app starts.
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
        OnChange?.Invoke();
    }
    public async Task LoginAsync(string token)
    {
        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
        IsLoggedIn = true;
        OnChange?.Invoke();
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        IsLoggedIn = false;
        OnChange?.Invoke();
    }
    // Reads the "exp" claim from the JWT payload.
    // The signature is not checked here, the API does that. This is only for the UI state.
    private static bool IsExpired(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return true;

            // JWT uses Base64Url, so convert it to normal Base64 and add the missing padding.
            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            using var doc = JsonDocument.Parse(Convert.FromBase64String(payload));
            if (!doc.RootElement.TryGetProperty("exp", out var exp)) return true;

            return DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()) <= DateTimeOffset.UtcNow;
        }
        catch
        {
            // A token we cannot read is treated as expired.
            return true;
        }
    }
}

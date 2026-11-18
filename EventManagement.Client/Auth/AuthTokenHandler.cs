using System.Net;
using System.Net.Http.Headers;
using EventManagement.Client.Auth;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EventManagement.Client.Auth;

// Adds the stored JWT to every outgoing API request.
// If the API answers 401 to a request that carried a token, the session has ended:
// log out and send the user to the login page.
public class AuthTokenHandler(IJSRuntime js, AuthStateService auth, NavigationManager nav) : DelegatingHandler
{
    // Must match the key used by AuthStateService.
    private const string TokenKey = "authToken";

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Read the token from localStorage on each request, so login and logout take effect immediately.
        var token = await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        var hasToken = !string.IsNullOrEmpty(token);

        if (hasToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        // Login returns 401 for a wrong password. That is not an expired session,
        // so the login call is excluded and its error stays on the login page.
        if (hasToken && response.StatusCode == HttpStatusCode.Unauthorized && !IsLoginCall(request))
        {
            await auth.LogoutAsync();
            nav.NavigateTo("login?expired=true");
        }

        return response;
    }

    private static bool IsLoginCall(HttpRequestMessage request) =>
        request.RequestUri?.AbsolutePath.EndsWith("/api/auth/login", StringComparison.OrdinalIgnoreCase) == true;
}
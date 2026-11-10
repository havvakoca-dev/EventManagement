using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace EventManagement.Client.Auth;

// Adds the stored JWT to every outgoing API request.
public class AuthTokenHandler(IJSRuntime js) : DelegatingHandler
{
    // Must match the key used by Login.razor.
    private const string TokenKey = "authToken";

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Read the token from localStorage on each request, so login and logout take effect immediately.
        var token = await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
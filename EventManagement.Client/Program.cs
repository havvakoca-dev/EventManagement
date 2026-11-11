using EventManagement.Client;
using EventManagement.Client.Auth;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl is missing in wwwroot/appsettings.json.");

// The auth handler runs first and adds the token, then passes the request to the browser handler.
builder.Services.AddTransient<AuthTokenHandler>();
builder.Services.AddScoped<AuthStateService>();

builder.Services.AddScoped(sp =>
{
    var authHandler = sp.GetRequiredService<AuthTokenHandler>();
    authHandler.InnerHandler = new HttpClientHandler();

    return new HttpClient(authHandler) { BaseAddress = new Uri(apiBaseUrl) };
});

var host = builder.Build();

// Restore the login state from localStorage before the first page renders.
await host.Services.GetRequiredService<AuthStateService>().InitializeAsync();

await host.RunAsync();

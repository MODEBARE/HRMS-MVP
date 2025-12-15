using Hrms.BlazorServer.Auth;
using Hrms.BlazorServer.Components;
using Hrms.BlazorServer.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// 1. Razor components + interactive server mode
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Blazor auth & DI
builder.Services.AddAuthenticationCore();
builder.Services.AddAuthorizationCore();

// 3. Custom auth state provider
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

// 4. HttpClient for calling the API
// ⚠️ Make sure this port (5001) matches the port where Hrms.Api is listening.
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5001/")
});

// 5. AuthService
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
using Hrms.BlazorServer.Auth;
using Hrms.BlazorServer.Components;
using Hrms.BlazorServer.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// 1. Razor components + interactive server mode (new .NET 8 style)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Blazor auth & DI (client-side auth state)
builder.Services.AddAuthenticationCore();
builder.Services.AddAuthorizationCore();

//
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<LeaveRequestService>();
builder.Services.AddScoped<FileUploadService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<RoleService>();



builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => 
    sp.GetRequiredService<CustomAuthStateProvider>());


// 3. HttpClient for calling the API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5001/") // <-- your Hrms.Api base URL
});

// 4. AuthService
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Routing first
app.UseRouting();

// (later you could add app.UseAuthentication(); app.UseAuthorization(); here if needed)

// ✅ Anti-forgery MUST be after routing and before endpoints
app.UseAntiforgery();

// Map Razor Components (no MapBlazorHub / AddServerSideBlazor needed)
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
using System.Security.Claims;
using Hrms.BlazorServer.Models.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace Hrms.BlazorServer.Auth;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());
    
    private ClaimsPrincipal _currentUser;
    private string? _token;
    private string? _employeeId;

    public CustomAuthStateProvider()
    {
        _currentUser = _anonymous;
    }

    public string? Token => _token;
    public string? EmployeeId => _employeeId;

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_currentUser));
    }

    public Task MarkUserAsAuthenticated(AuthResponse auth)
    {
        if (auth is null || string.IsNullOrWhiteSpace(auth.Token))
        {
            _currentUser = _anonymous;
            _token = null;
            _employeeId = null;

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
            return Task.CompletedTask;
        }

        _token = auth.Token;
        _employeeId = auth.EmployeeId;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, auth.Email ?? string.Empty),
            new Claim(ClaimTypes.Email, auth.Email ?? string.Empty),
        };

        if (!string.IsNullOrWhiteSpace(auth.Role))
        {
            claims.Add(new Claim(ClaimTypes.Role, auth.Role!));
        }

        if (!string.IsNullOrWhiteSpace(auth.EmployeeId))
        {
            claims.Add(new Claim("employeeId", auth.EmployeeId!));
        }

        var identity = new ClaimsIdentity(claims, "jwt");
        _currentUser = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(_currentUser))
        );

        return Task.CompletedTask;
    }

    public Task MarkUserAsLoggedOut()
    {
        _currentUser = _anonymous;
        _token = null;
        _employeeId = null;

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
        return Task.CompletedTask;
    }
}

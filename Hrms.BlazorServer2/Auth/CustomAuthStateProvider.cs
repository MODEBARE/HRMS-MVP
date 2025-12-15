using System.Security.Claims;
using Hrms.BlazorServer.Models.Auth;
using Microsoft.AspNetCore.Components.Authorization;

namespace Hrms.BlazorServer.Auth;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());
    
    private ClaimsPrincipal _currentUser;
    private string? _token;

    public CustomAuthStateProvider()
    {
        _currentUser = _anonymous;
    }

    public string? Token => _token;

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
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
            return Task.CompletedTask;
        }

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, auth.Email ?? string.Empty),
            new Claim(ClaimTypes.Email, auth.Email ?? string.Empty),
        }, authenticationType: "jwt");

        if (!string.IsNullOrWhiteSpace(auth.Role))
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, auth.Role!));
        }

        _currentUser = new ClaimsPrincipal(identity);
        _token = auth.Token;

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
        return Task.CompletedTask;
    }

    public Task MarkUserAsLoggedOut()
    {
        _currentUser = _anonymous;
        _token = null;

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
        return Task.CompletedTask;
    }
}
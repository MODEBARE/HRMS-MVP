using System.Net.Http.Json;
using System.Security.Claims;
using Hrms.BlazorServer.Auth;
using Hrms.BlazorServer.Models.Auth;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Hrms.BlazorServer.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly CustomAuthStateProvider _authStateProvider;
    private readonly NavigationManager _navigationManager;

    public AuthService(
        HttpClient httpClient,
        AuthenticationStateProvider authenticationStateProvider,
        NavigationManager navigationManager)
    {
        _httpClient = httpClient;
        _authStateProvider = (CustomAuthStateProvider)authenticationStateProvider;
        _navigationManager = navigationManager;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var request = new LoginRequest
        {
            Email = email,
            Password = password
        };

        var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

        if (!response.IsSuccessStatusCode)
            return false;

        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();

        if (authResponse is null || string.IsNullOrWhiteSpace(authResponse.Token))
            return false;

        await _authStateProvider.MarkUserAsAuthenticated(authResponse);

        return true;
    }

    public async Task LogoutAsync()
    {
        await _authStateProvider.MarkUserAsLoggedOut();
        _navigationManager.NavigateTo("/login");
    }
    
    public string? GetRole()
    {
        var state = _authStateProvider.GetAuthenticationStateAsync().Result;
        return state.User.FindFirst(ClaimTypes.Role)?.Value;
    }

    public string? GetEmail()
    {
        var state = _authStateProvider.GetAuthenticationStateAsync().Result;
        return state.User.FindFirst(ClaimTypes.Email)?.Value;
    }

    public string? GetToken() => _authStateProvider.Token;

    // NEW
    public string? GetEmployeeId() => _authStateProvider.EmployeeId;
}
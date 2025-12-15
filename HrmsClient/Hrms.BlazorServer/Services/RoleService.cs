using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Hrms.BlazorServer.Services;

public class RoleService
{
    private readonly AuthenticationStateProvider _authStateProvider;

    public RoleService(AuthenticationStateProvider provider)
    {
        _authStateProvider = provider;
    }

    public async Task<string?> GetRoleAsync()
    {
        var state = await _authStateProvider.GetAuthenticationStateAsync();
        var user = state.User;

        if (!user.Identity?.IsAuthenticated ?? true)
            return null;

        return user.FindFirst(ClaimTypes.Role)?.Value;
    }

    public async Task<bool> IsAdminOrHR()
    {
        var role = await GetRoleAsync();
        return role == "Admin" || role == "HR";
    }

    public async Task<bool> IsEmployee()
    {
        var role = await GetRoleAsync();
        return role == "Employee";
    }
}
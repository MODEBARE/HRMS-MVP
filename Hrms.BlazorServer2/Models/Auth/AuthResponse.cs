namespace Hrms.BlazorServer.Models.Auth;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? Role { get; set; }

    public DateTime ExpiresAt { get; set; }
}
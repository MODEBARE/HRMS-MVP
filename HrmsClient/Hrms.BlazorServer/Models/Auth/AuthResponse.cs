namespace Hrms.BlazorServer.Models.Auth;


public class AuthResponse
{
    public string Token { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string EmployeeId { get; set; } = string.Empty;

    // NEW
    public string FullName { get; set; } = string.Empty;

    // NEW
    public DateTime ExpiresAt { get; set; }
}

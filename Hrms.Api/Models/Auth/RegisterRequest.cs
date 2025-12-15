namespace Hrms.Api.Models.Auth;

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    // "Admin", "HR", or "Employee"
    public string Role { get; set; } = "Employee";
}
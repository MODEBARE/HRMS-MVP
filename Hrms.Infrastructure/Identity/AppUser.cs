using Microsoft.AspNetCore.Identity;

namespace Hrms.Infrastructure.Identity;

public class AppUser : IdentityUser
{
    // You can extend this later (e.g. link to EmployeeId)
    public string? FullName { get; set; }
}
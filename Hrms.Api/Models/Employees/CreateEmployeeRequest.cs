using System.ComponentModel.DataAnnotations;
using Hrms.Domain.Enums;

namespace Hrms.Api.Models.Employees;

public class CreateEmployeeRequest
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;

    [Required] [EmailAddress] public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public DateTime? DateOfBirth { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;

    public string JobTitle { get; set; } = string.Empty;

    [Required] public int DepartmentId { get; set; }

    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Active;

    public int AnnualLeaveBalance { get; set; } = 20;

    public string? ProfileImagePath { get; set; }
}

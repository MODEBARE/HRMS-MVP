using Hrms.Domain.Enums;

namespace Hrms.Api.Models.Employees;

public class EmployeeDto
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    public DateTime? DateOfBirth { get; set; }
    public DateTime HireDate { get; set; }

    public string JobTitle { get; set; } = string.Empty;

    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public EmploymentStatus EmploymentStatus { get; set; }

    public int AnnualLeaveBalance { get; set; }

    public string? ProfileImagePath { get; set; }
}

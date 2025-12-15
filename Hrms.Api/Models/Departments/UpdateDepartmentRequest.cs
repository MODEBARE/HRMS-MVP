using System.ComponentModel.DataAnnotations;

namespace Hrms.Api.Models.Departments;

public class UpdateDepartmentRequest
{
    [Required] 
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

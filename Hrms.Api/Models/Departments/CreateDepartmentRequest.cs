using System.ComponentModel.DataAnnotations;

namespace Hrms.Api.Models.Departments;

public class CreateDepartmentRequest
{
    [Required] 
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}

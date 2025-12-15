namespace Hrms.Api.Models.Departments;

public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
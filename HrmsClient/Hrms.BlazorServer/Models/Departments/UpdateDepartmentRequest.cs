namespace Hrms.BlazorServer.Models.Departments;

public class UpdateDepartmentRequest
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}
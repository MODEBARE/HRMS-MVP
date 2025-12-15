namespace Hrms.BlazorServer.Models.Departments;

public class CreateDepartmentRequest
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}
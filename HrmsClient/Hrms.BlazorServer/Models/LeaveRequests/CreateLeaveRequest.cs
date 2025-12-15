using System.ComponentModel.DataAnnotations;

namespace Hrms.BlazorServer.Models.LeaveRequests;

public class CreateLeaveRequest
{
    [Required] public int EmployeeId { get; set; }
    [Required] public DateTime StartDate { get; set; }
    [Required] public DateTime EndDate { get; set; }
    [Required] public LeaveType LeaveType { get; set; }

    public string? Reason { get; set; }
}
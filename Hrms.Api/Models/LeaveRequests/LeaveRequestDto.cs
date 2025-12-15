using Hrms.Domain.Enums;

namespace Hrms.Api.Models.LeaveRequests;


public class LeaveRequestDto
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public LeaveType LeaveType { get; set; }
    public LeaveStatus Status { get; set; }

    public string? Reason { get; set; }

    public int? ApprovedByEmployeeId { get; set; }
    public string? ApprovedByName { get; set; }

    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
}

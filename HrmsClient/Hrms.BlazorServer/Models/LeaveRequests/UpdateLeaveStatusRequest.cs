
namespace Hrms.BlazorServer.Models.LeaveRequests;

public class UpdateLeaveStatusRequest
{
    public LeaveStatus Status { get; set; }
    public int ApprovedByEmployeeId { get; set; }
}
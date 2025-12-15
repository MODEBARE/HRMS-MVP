using Hrms.Domain.Enums;

namespace Hrms.Api.Models.LeaveRequests;

public class UpdateLeaveStatusRequest
{
    public LeaveStatus Status { get; set; }
    public int? ApprovedByEmployeeId { get; set; }
}

namespace Hrms.Api.Models.LeaveRequests;

using Hrms.Domain.Entities;

public static class LeaveRequestMapper
{
    public static LeaveRequestDto ToDto(LeaveRequest l)
    {
        return new LeaveRequestDto
        {
            Id = l.Id,
            EmployeeId = l.EmployeeId,
            EmployeeName = $"{l.Employee?.FirstName} {l.Employee?.LastName}",

            StartDate = l.StartDate,
            EndDate = l.EndDate,
            LeaveType = l.LeaveType,
            Status = l.Status,
            Reason = l.Reason,

            ApprovedByEmployeeId = l.ApprovedByEmployeeId,
            ApprovedByName = l.ApprovedByEmployee == null
                ? null
                : $"{l.ApprovedByEmployee.FirstName} {l.ApprovedByEmployee.LastName}",

            RequestedAt = l.RequestedAt,
            ApprovedAt = l.ApprovedAt
        };
    }
}

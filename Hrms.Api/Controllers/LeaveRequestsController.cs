using Hrms.Api.Models.LeaveRequests;
using Hrms.Domain.Entities;
using Hrms.Domain.Enums;
using Hrms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestsController : ControllerBase
{
    private readonly HrmsDbContext _db;

    public LeaveRequestsController(HrmsDbContext db)
    {
        _db = db;
    }

    // GET all
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.LeaveRequests
            .Include(e => e.Employee)
            .Include(e => e.ApprovedByEmployee)
            .ToListAsync();

        return Ok(list.Select(LeaveRequestMapper.ToDto));
    }

    // GET by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.LeaveRequests
            .Include(e => e.Employee)
            .Include(e => e.ApprovedByEmployee)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item == null)
            return NotFound();

        return Ok(LeaveRequestMapper.ToDto(item));
    }

    // POST (Employee submits leave)
    [HttpPost]
    public async Task<IActionResult> Create(CreateLeaveRequest model)
    {
        var employee = await _db.Employees.FindAsync(model.EmployeeId);
        if (employee == null)
            return BadRequest("Employee not found");

        // check overlapping dates
        bool overlap = await _db.LeaveRequests
            .AnyAsync(l =>
                l.EmployeeId == model.EmployeeId &&
                l.Status != LeaveStatus.Rejected &&
                model.StartDate <= l.EndDate &&
                model.EndDate >= l.StartDate
            );

        if (overlap)
            return BadRequest("Leave dates overlap existing request");

        var leave = new LeaveRequest
        {
            EmployeeId = model.EmployeeId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            LeaveType = model.LeaveType,
            Reason = model.Reason,
            Status = LeaveStatus.Pending
        };

        _db.LeaveRequests.Add(leave);
        await _db.SaveChangesAsync();

        return Ok(LeaveRequestMapper.ToDto(leave));
    }

    // HR approves/rejects
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateLeaveStatusRequest request)
    {
        var leave = await _db.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (leave == null)
            return NotFound();

        if (leave.Status != LeaveStatus.Pending)
            return BadRequest("Only pending requests can be modified");

        leave.Status = request.Status;
        leave.ApprovedByEmployeeId = request.ApprovedByEmployeeId;
        leave.ApprovedAt = DateTime.UtcNow;

        // deduct leave balance only when approved
        if (request.Status == LeaveStatus.Approved)
        {
            int days = (int)(leave.EndDate - leave.StartDate).TotalDays + 1;
            leave.Employee!.AnnualLeaveBalance -= days;
        }

        await _db.SaveChangesAsync();

        return Ok(LeaveRequestMapper.ToDto(leave));
    }
}

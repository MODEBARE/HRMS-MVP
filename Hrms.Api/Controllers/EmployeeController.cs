using Hrms.Api.Models.Employees;
using Hrms.Domain.Entities;
using Hrms.Infrastructure;
using Hrms.Infrastructure.Identity;
using Hrms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly HrmsDbContext _db;
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _configuration;

    public EmployeesController(
        HrmsDbContext db,
        UserManager<AppUser> userManager,
        IConfiguration configuration)
    {
        _db = db;
        _userManager = userManager;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll()
    {
        var employees = await _db.Employees
            .Include(e => e.Department)
            .ToListAsync();

        return Ok(employees.Select(MapToDto));
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        var emp = await _db.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (emp == null)
            return NotFound();

        var dto = new EmployeeDto
        {
            Id = emp.Id,
            FirstName = emp.FirstName,
            LastName = emp.LastName,
            Email = emp.Email,
            PhoneNumber = emp.PhoneNumber,
            JobTitle = emp.JobTitle,
            DepartmentId = emp.DepartmentId,
            DepartmentName = emp.Department?.Name ?? "",
            AnnualLeaveBalance = emp.AnnualLeaveBalance,
            ProfileImagePath = emp.ProfileImagePath
        };

        return Ok(dto);
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> Get(int id)
    {
        var employee = await _db.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return NotFound();

        return Ok(MapToDto(employee));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeRequest req)
    {
        // Check if user with this email already exists
        var existingUser = await _userManager.FindByEmailAsync(req.Email);
        if (existingUser != null)
        {
            return BadRequest("A user account with this email already exists.");
        }

        // Create employee record
        var emp = new Employee
        {
            FirstName = req.FirstName,
            LastName = req.LastName,
            Email = req.Email,
            PhoneNumber = req.PhoneNumber,
            DateOfBirth = req.DateOfBirth,
            HireDate = req.HireDate,
            JobTitle = req.JobTitle,
            DepartmentId = req.DepartmentId,
            EmploymentStatus = req.EmploymentStatus,
            AnnualLeaveBalance = req.AnnualLeaveBalance,
            ProfileImagePath = req.ProfileImagePath
        };

        _db.Employees.Add(emp);
        await _db.SaveChangesAsync();

        // Automatically create user account with default password
        try
        {
            var defaultPassword = _configuration["EmployeeSettings:DefaultPassword"] ?? "Employee123";
            var fullName = $"{req.FirstName} {req.LastName}";

            var user = new AppUser
            {
                UserName = req.Email,
                Email = req.Email,
                EmailConfirmed = true,
                FullName = fullName
            };

            var createUserResult = await _userManager.CreateAsync(user, defaultPassword);
            
            if (createUserResult.Succeeded)
            {
                // Assign Employee role
                await _userManager.AddToRoleAsync(user, "Employee");
            }
            else
            {
                // If user creation fails, log errors but don't fail the employee creation
                // In production, you might want to handle this differently
                var errors = string.Join(", ", createUserResult.Errors.Select(e => e.Description));
                // You could log this or return a warning
            }
        }
        catch (Exception ex)
        {
            // Log the exception but don't fail employee creation
            // In production, use proper logging
            Console.WriteLine($"Failed to create user account for employee {req.Email}: {ex.Message}");
        }

        return CreatedAtAction(nameof(Get), new { id = emp.Id }, MapToDto(emp));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, UpdateEmployeeRequest req)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null)
            return NotFound();

        emp.FirstName = req.FirstName;
        emp.LastName = req.LastName;
        emp.Email = req.Email;
        emp.PhoneNumber = req.PhoneNumber;
        emp.DateOfBirth = req.DateOfBirth;
        emp.HireDate = req.HireDate;
        emp.JobTitle = req.JobTitle;
        emp.DepartmentId = req.DepartmentId;
        emp.EmploymentStatus = req.EmploymentStatus;
        emp.AnnualLeaveBalance = req.AnnualLeaveBalance;
        emp.ProfileImagePath = req.ProfileImagePath;

        await _db.SaveChangesAsync();

        return Ok(MapToDto(emp));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await _db.Employees.FindAsync(id);
        if (emp == null)
            return NotFound();

        _db.Employees.Remove(emp);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static EmployeeDto MapToDto(Employee e)
    {
        return new EmployeeDto
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Email = e.Email,
            PhoneNumber = e.PhoneNumber,
            DateOfBirth = e.DateOfBirth,
            HireDate = e.HireDate,
            JobTitle = e.JobTitle,
            DepartmentId = e.DepartmentId,
            DepartmentName = e.Department?.Name ?? "",
            EmploymentStatus = e.EmploymentStatus,
            AnnualLeaveBalance = e.AnnualLeaveBalance,
            ProfileImagePath = e.ProfileImagePath
        };
    }
}

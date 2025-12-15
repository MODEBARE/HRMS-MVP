

using Hrms.Api.Models.Departments;
using Hrms.Domain.Entities;
using Hrms.Infrastructure;
using Hrms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly HrmsDbContext _db;
    public DepartmentsController(HrmsDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAll()
    {
        var depts = await _db.Departments.ToListAsync();
        return Ok(depts.Select(MapToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> Get(int id)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept == null) return NotFound();
        return Ok(MapToDto(dept));
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> Create(CreateDepartmentRequest req)
    {
        var dept = new Department
        {
            Name = req.Name,
            Description = req.Description,
            IsActive = true
        };

        _db.Departments.Add(dept);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = dept.Id }, MapToDto(dept));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> Update(int id, UpdateDepartmentRequest req)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept == null) return NotFound();

        dept.Name = req.Name;
        dept.Description = req.Description;
        dept.IsActive = req.IsActive;

        await _db.SaveChangesAsync();
        return Ok(MapToDto(dept));
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var dept = await _db.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dept == null)
            return NotFound();

        if (dept.Employees.Any())
        {
            return BadRequest("Department has assigned employees and cannot be deleted.");
        }
        _db.Departments.Remove(dept);
        await _db.SaveChangesAsync();
        return NoContent();
    }


    private static DepartmentDto MapToDto(Department d) =>
        new()
        {
            Id = d.Id,
            Name = d.Name,
            Description = d.Description,
            IsActive = d.IsActive
        };
}

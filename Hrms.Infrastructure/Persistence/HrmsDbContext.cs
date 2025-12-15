using Hrms.Domain.Entities;
using Hrms.Domain.Enums;
using Hrms.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hrms.Infrastructure.Persistence;

public class HrmsDbContext : IdentityDbContext<AppUser, IdentityRole, string>
{
    public HrmsDbContext(DbContextOptions<HrmsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Employee - Department
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Employee - LeaveRequests (created by employee)
        modelBuilder.Entity<LeaveRequest>()
            .HasOne(l => l.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(l => l.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // ApprovedBy relationship (optional)
        modelBuilder.Entity<LeaveRequest>()
            .HasOne(l => l.ApprovedByEmployee)
            .WithMany()
            .HasForeignKey(l => l.ApprovedByEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Engineering", Description = "Software & IT" },
            new Department { Id = 2, Name = "Human Resources", Description = "HR & Talent Management" },
            new Department { Id = 3, Name = "Finance", Description = "Accounts & Payroll" }
        );
        
        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                Id = 1,
                FirstName = "Elijah",
                LastName = "Ariyibi",
                Email = "elijah.ariyibi@hrms.local",
                PhoneNumber = "08012345678",
                DateOfBirth = new DateTime(1995, 5, 12),
                HireDate = DateTime.UtcNow.AddYears(-2),
                JobTitle = ".NET Developer",
                DepartmentId = 1,
                EmploymentStatus = EmploymentStatus.Active,
                AnnualLeaveBalance = 20,
                ProfileImagePath = null
            },
            new Employee
            {
                Id = 2,
                FirstName = "Ada",
                LastName = "Okafor",
                Email = "ada.okafor@hrms.local",
                PhoneNumber = "08087654321",
                DateOfBirth = new DateTime(1990, 3, 18),
                HireDate = DateTime.UtcNow.AddYears(-1),
                JobTitle = "HR Manager",
                DepartmentId = 2,
                EmploymentStatus = EmploymentStatus.Active,
                AnnualLeaveBalance = 20,
                ProfileImagePath = null
            }
        );


    }
}
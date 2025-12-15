using Hrms.Domain.Entities;
using Hrms.Domain.Enums;
using Hrms.Infrastructure.Identity;
using Hrms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

public static class SeedData
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var db = services.GetRequiredService<HrmsDbContext>();

        // ===== Seed Roles =====
        string[] roles = { "Admin", "HR", "Employee" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // ===== Seed Admin User =====
        var adminEmail = "admin@hrms.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Administrator"
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");

            if (!result.Succeeded)
                throw new Exception("Failed to create admin user: " +
                                    string.Join(", ", result.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // ===== Seed Departments =====
        if (!db.Departments.Any())
        {
            db.Departments.AddRange(
                new Department { Id = 1, Name = "Engineering", Description = "Software & IT" },
                new Department { Id = 2, Name = "Human Resources", Description = "HR & Talent Management" },
                new Department { Id = 3, Name = "Finance", Description = "Accounts & Payroll" }
            );
        }

        // ===== Seed Employees =====
        if (!db.Employees.Any())
        {
            db.Employees.AddRange(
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
                    AnnualLeaveBalance = 20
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
                    AnnualLeaveBalance = 20
                }
            );
        }

        await db.SaveChangesAsync();
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Entities.Identity;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Entities.Leave;
using HRPortal.Domain.Entities.Common;
using HRPortal.Domain.Enums;

namespace HRPortal.Infrastructure.Data.Seeding;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(HRPortalDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await SeedRolesAsync(roleManager);
        await SeedUsersAsync(userManager);
        await SeedDepartmentsAsync(context);
        await SeedJobTitlesAsync(context);
        await SeedLocationsAsync(context);
        await SeedShiftsAsync(context);
        await SeedLeaveTypesAsync(context);
        await SeedHolidaysAsync(context);
        await SeedEmployeesAsync(context);
        await SeedLeaveBalancesAsync(context);
        await SeedSampleLeaveRequestsAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[] { "SuperAdmin", "HR", "Manager", "Employee" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
    {
        var users = new[]
        {
            new { Email = "superadmin@company.local", FirstName = "Super", LastName = "Admin", Role = "SuperAdmin" },
            new { Email = "hr@company.local", FirstName = "HR", LastName = "Manager", Role = "HR" },
            new { Email = "manager@company.local", FirstName = "Team", LastName = "Manager", Role = "Manager" },
            new { Email = "employee@company.local", FirstName = "John", LastName = "Employee", Role = "Employee" }
        };

        foreach (var userData in users)
        {
            if (await userManager.FindByEmailAsync(userData.Email) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = userData.Email,
                    Email = userData.Email,
                    FirstName = userData.FirstName,
                    LastName = userData.LastName,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(user, "P@ssw0rd!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, userData.Role);
                    
                    // Add claims based on role
                    var claims = GetClaimsForRole(userData.Role);
                    foreach (var claim in claims)
                    {
                        await userManager.AddClaimAsync(user, claim);
                    }
                }
            }
        }
    }

    private static List<System.Security.Claims.Claim> GetClaimsForRole(string role)
    {
        var claims = new List<System.Security.Claims.Claim>();

        switch (role)
        {
            case "SuperAdmin":
                claims.AddRange(new[]
                {
                    new System.Security.Claims.Claim("permission", "Employees.Read"),
                    new System.Security.Claims.Claim("permission", "Employees.Write"),
                    new System.Security.Claims.Claim("permission", "Leaves.Approve"),
                    new System.Security.Claims.Claim("permission", "Payroll.Run"),
                    new System.Security.Claims.Claim("permission", "Recruitment.Manage"),
                    new System.Security.Claims.Claim("permission", "Performance.Review")
                });
                break;
            case "HR":
                claims.AddRange(new[]
                {
                    new System.Security.Claims.Claim("permission", "Employees.Read"),
                    new System.Security.Claims.Claim("permission", "Employees.Write"),
                    new System.Security.Claims.Claim("permission", "Leaves.Approve"),
                    new System.Security.Claims.Claim("permission", "Payroll.Run"),
                    new System.Security.Claims.Claim("permission", "Recruitment.Manage"),
                    new System.Security.Claims.Claim("permission", "Performance.Review")
                });
                break;
            case "Manager":
                claims.AddRange(new[]
                {
                    new System.Security.Claims.Claim("permission", "Employees.Read"),
                    new System.Security.Claims.Claim("permission", "Leaves.Approve"),
                    new System.Security.Claims.Claim("permission", "Performance.Review")
                });
                break;
            case "Employee":
                claims.Add(new System.Security.Claims.Claim("permission", "Employees.Read"));
                break;
        }

        return claims;
    }

    private static async Task SeedDepartmentsAsync(HRPortalDbContext context)
    {
        if (!await context.Departments.AnyAsync())
        {
            var departments = new[]
            {
                new Department { Name = "Information Technology", Code = "IT", Description = "IT Department" },
                new Department { Name = "Human Resources", Code = "HR", Description = "HR Department" },
                new Department { Name = "Finance", Code = "FIN", Description = "Finance Department" },
                new Department { Name = "Marketing", Code = "MKT", Description = "Marketing Department" },
                new Department { Name = "Sales", Code = "SAL", Description = "Sales Department" },
                new Department { Name = "Operations", Code = "OPS", Description = "Operations Department" }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedJobTitlesAsync(HRPortalDbContext context)
    {
        if (!await context.JobTitles.AnyAsync())
        {
            var jobTitles = new[]
            {
                new JobTitle { Title = "Software Engineer", Code = "SE", Level = 1, MinSalary = 50000, MaxSalary = 80000 },
                new JobTitle { Title = "Senior Software Engineer", Code = "SSE", Level = 2, MinSalary = 80000, MaxSalary = 120000 },
                new JobTitle { Title = "Team Lead", Code = "TL", Level = 3, MinSalary = 100000, MaxSalary = 150000 },
                new JobTitle { Title = "HR Manager", Code = "HRM", Level = 3, MinSalary = 80000, MaxSalary = 120000 },
                new JobTitle { Title = "HR Executive", Code = "HRE", Level = 2, MinSalary = 40000, MaxSalary = 70000 },
                new JobTitle { Title = "Finance Manager", Code = "FM", Level = 3, MinSalary = 90000, MaxSalary = 140000 },
                new JobTitle { Title = "Marketing Manager", Code = "MM", Level = 3, MinSalary = 80000, MaxSalary = 130000 }
            };

            context.JobTitles.AddRange(jobTitles);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedLocationsAsync(HRPortalDbContext context)
    {
        if (!await context.Locations.AnyAsync())
        {
            var locations = new[]
            {
                new Location 
                { 
                    Name = "Head Office", 
                    Code = "HO", 
                    Address = "123 Business St", 
                    City = "New York", 
                    State = "NY", 
                    PostalCode = "10001", 
                    Country = "USA",
                    TimeZone = "America/New_York"
                },
                new Location 
                { 
                    Name = "Branch Office", 
                    Code = "BO", 
                    Address = "456 Corporate Ave", 
                    City = "Los Angeles", 
                    State = "CA", 
                    PostalCode = "90001", 
                    Country = "USA",
                    TimeZone = "America/Los_Angeles"
                }
            };

            context.Locations.AddRange(locations);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedShiftsAsync(HRPortalDbContext context)
    {
        if (!await context.Shifts.AnyAsync())
        {
            var shifts = new[]
            {
                new Shift { Name = "Day Shift", StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), WorkingHours = 8 },
                new Shift { Name = "Night Shift", StartTime = new TimeSpan(22, 0, 0), EndTime = new TimeSpan(6, 0, 0), WorkingHours = 8 },
                new Shift { Name = "Flexible", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(18, 0, 0), WorkingHours = 8 }
            };

            context.Shifts.AddRange(shifts);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedLeaveTypesAsync(HRPortalDbContext context)
    {
        if (!await context.LeaveTypes.AnyAsync())
        {
            var leaveTypes = new[]
            {
                new LeaveType 
                { 
                    Name = "Annual Leave", 
                    Code = "AL", 
                    IsAccrued = true, 
                    DefaultDays = 21, 
                    MaxDays = 30, 
                    CarryForward = true, 
                    MaxCarryForwardDays = 5,
                    CanEncash = true,
                    MaxEncashDays = 10,
                    Color = "#4CAF50"
                },
                new LeaveType 
                { 
                    Name = "Sick Leave", 
                    Code = "SL", 
                    IsAccrued = true, 
                    DefaultDays = 10, 
                    MaxDays = 15, 
                    CarryForward = false,
                    RequiresApproval = false,
                    Color = "#F44336"
                },
                new LeaveType 
                { 
                    Name = "Maternity Leave", 
                    Code = "ML", 
                    IsAccrued = false, 
                    DefaultDays = 90, 
                    MaxDays = 120, 
                    CarryForward = false,
                    MinDaysNotice = 30,
                    Color = "#E91E63"
                },
                new LeaveType 
                { 
                    Name = "Paternity Leave", 
                    Code = "PL", 
                    IsAccrued = false, 
                    DefaultDays = 15, 
                    MaxDays = 21, 
                    CarryForward = false,
                    MinDaysNotice = 7,
                    Color = "#2196F3"
                },
                new LeaveType 
                { 
                    Name = "Casual Leave", 
                    Code = "CL", 
                    IsAccrued = true, 
                    DefaultDays = 12, 
                    MaxDays = 15, 
                    CarryForward = false,
                    Color = "#FF9800"
                }
            };

            context.LeaveTypes.AddRange(leaveTypes);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedHolidaysAsync(HRPortalDbContext context)
    {
        if (!await context.Holidays.AnyAsync())
        {
            var currentYear = DateTime.Now.Year;
            var holidays = new[]
            {
                new Holiday { Name = "New Year's Day", Date = new DateTime(currentYear, 1, 1) },
                new Holiday { Name = "Independence Day", Date = new DateTime(currentYear, 7, 4) },
                new Holiday { Name = "Christmas Day", Date = new DateTime(currentYear, 12, 25) },
                new Holiday { Name = "Thanksgiving", Date = new DateTime(currentYear, 11, 23) }
            };

            context.Holidays.AddRange(holidays);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedEmployeesAsync(HRPortalDbContext context)
    {
        if (!await context.Employees.AnyAsync())
        {
            var itDept = await context.Departments.FirstAsync(d => d.Code == "IT");
            var hrDept = await context.Departments.FirstAsync(d => d.Code == "HR");
            var seTitle = await context.JobTitles.FirstAsync(jt => jt.Code == "SE");
            var hrTitle = await context.JobTitles.FirstAsync(jt => jt.Code == "HRM");
            var location = await context.Locations.FirstAsync();
            var shift = await context.Shifts.FirstAsync();

            var employees = new[]
            {
                new Employee
                {
                    EmployeeNumber = "EMP001",
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@company.local",
                    DateOfBirth = new DateTime(1990, 5, 15),
                    Gender = Gender.Male,
                    MaritalStatus = MaritalStatus.Single,
                    HireDate = new DateTime(2023, 1, 15),
                    EmploymentType = EmploymentType.FullTime,
                    DepartmentId = itDept.Id,
                    JobTitleId = seTitle.Id,
                    LocationId = location.Id,
                    ShiftId = shift.Id,
                    BaseSalary = 75000,
                    PhoneNumber = "+1-555-0101",
                    Address = "123 Main St",
                    City = "New York",
                    State = "NY",
                    PostalCode = "10001",
                    Country = "USA"
                },
                new Employee
                {
                    EmployeeNumber = "EMP002",
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@company.local",
                    DateOfBirth = new DateTime(1988, 8, 22),
                    Gender = Gender.Female,
                    MaritalStatus = MaritalStatus.Married,
                    HireDate = new DateTime(2022, 6, 1),
                    EmploymentType = EmploymentType.FullTime,
                    DepartmentId = hrDept.Id,
                    JobTitleId = hrTitle.Id,
                    LocationId = location.Id,
                    ShiftId = shift.Id,
                    BaseSalary = 95000,
                    PhoneNumber = "+1-555-0102",
                    Address = "456 Oak Ave",
                    City = "New York",
                    State = "NY",
                    PostalCode = "10002",
                    Country = "USA"
                }
            };

            context.Employees.AddRange(employees);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedLeaveBalancesAsync(HRPortalDbContext context)
    {
        if (!await context.LeaveBalances.AnyAsync())
        {
            var employees = await context.Employees.ToListAsync();
            var leaveTypes = await context.LeaveTypes.ToListAsync();
            var currentYear = DateTime.Now.Year;

            var balances = new List<LeaveBalance>();

            foreach (var employee in employees)
            {
                foreach (var leaveType in leaveTypes)
                {
                    balances.Add(new LeaveBalance
                    {
                        EmployeeId = employee.Id,
                        LeaveTypeId = leaveType.Id,
                        Year = currentYear,
                        AvailableDays = leaveType.DefaultDays,
                        AccruedToDate = leaveType.DefaultDays,
                        UsedDays = 0,
                        CarriedForwardDays = 0,
                        LastAccrualDate = DateTime.UtcNow
                    });
                }
            }

            context.LeaveBalances.AddRange(balances);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedSampleLeaveRequestsAsync(HRPortalDbContext context)
    {
        if (!await context.LeaveRequests.AnyAsync())
        {
            var employee = await context.Employees.FirstAsync();
            var annualLeave = await context.LeaveTypes.FirstAsync(lt => lt.Code == "AL");

            var leaveRequests = new[]
            {
                new LeaveRequest
                {
                    EmployeeId = employee.Id,
                    LeaveTypeId = annualLeave.Id,
                    StartDate = DateTime.Today.AddDays(30),
                    EndDate = DateTime.Today.AddDays(32),
                    DaysRequested = 3,
                    Reason = "Family vacation",
                    Status = LeaveStatus.Pending,
                    SubmittedDate = DateTime.UtcNow
                }
            };

            context.LeaveRequests.AddRange(leaveRequests);
            await context.SaveChangesAsync();
        }
    }
}

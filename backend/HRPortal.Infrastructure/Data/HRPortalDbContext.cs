using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Domain.Entities.Identity;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Entities.Leave;
using HRPortal.Domain.Entities.Attendance;
using HRPortal.Domain.Entities.Timesheet;
using HRPortal.Domain.Entities.Payroll;
using HRPortal.Domain.Entities.Performance;
using HRPortal.Domain.Entities.Recruitment;
using HRPortal.Domain.Entities.Documents;
using HRPortal.Domain.Entities.Common;
using System.Reflection;

namespace HRPortal.Infrastructure.Data;

public class HRPortalDbContext : IdentityDbContext<ApplicationUser>, IHRPortalDbContext
{
    public HRPortalDbContext(DbContextOptions<HRPortalDbContext> options) : base(options)
    {
    }

    // Organization
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<JobTitle> JobTitles { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Shift> Shifts { get; set; }
    
    // Leave Management
    public DbSet<LeaveType> LeaveTypes { get; set; }
    public DbSet<LeaveBalance> LeaveBalances { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    
    // Attendance & Timesheets
    public DbSet<Attendance> AttendanceRecords { get; set; }
    public DbSet<Timesheet> Timesheets { get; set; }
    public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
    
    // Payroll
    public DbSet<PayrollCalendar> PayrollCalendars { get; set; }
    public DbSet<PayRun> PayRuns { get; set; }
    public DbSet<Payslip> Payslips { get; set; }
    
    // Performance
    public DbSet<ReviewCycle> ReviewCycles { get; set; }
    public DbSet<PerformanceReview> PerformanceReviews { get; set; }
    public DbSet<Goal> Goals { get; set; }
    public DbSet<GoalReview> GoalReviews { get; set; }
    
    // Recruitment
    public DbSet<JobPosting> JobPostings { get; set; }
    public DbSet<Applicant> Applicants { get; set; }
    public DbSet<Interview> Interviews { get; set; }
    
    // Documents & Assets
    public DbSet<Document> Documents { get; set; }
    public DbSet<Asset> Assets { get; set; }
    
    // Common
    public DbSet<Holiday> Holidays { get; set; }
    public DbSet<Announcement> Announcements { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    
    // Identity
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        // Configure Identity table names
        modelBuilder.Entity<ApplicationUser>().ToTable("Users");
        modelBuilder.Entity<IdentityRole>().ToTable("Roles");
        modelBuilder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
    }
}

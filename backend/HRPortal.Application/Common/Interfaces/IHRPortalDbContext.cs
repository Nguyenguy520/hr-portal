using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Entities.Leave;
using HRPortal.Domain.Entities.Attendance;
using HRPortal.Domain.Entities.Timesheet;
using HRPortal.Domain.Entities.Payroll;
using HRPortal.Domain.Entities.Performance;
using HRPortal.Domain.Entities.Recruitment;
using HRPortal.Domain.Entities.Documents;
using HRPortal.Domain.Entities.Common;
using HRPortal.Domain.Entities.Identity;

namespace HRPortal.Application.Common.Interfaces;

public interface IHRPortalDbContext
{
    DbSet<Employee> Employees { get; }
    DbSet<Department> Departments { get; }
    DbSet<JobTitle> JobTitles { get; }
    DbSet<Location> Locations { get; }
    DbSet<Shift> Shifts { get; }
    DbSet<LeaveType> LeaveTypes { get; }
    DbSet<LeaveBalance> LeaveBalances { get; }
    DbSet<LeaveRequest> LeaveRequests { get; }
    DbSet<Attendance> AttendanceRecords { get; }
    DbSet<Timesheet> Timesheets { get; }
    DbSet<TimesheetEntry> TimesheetEntries { get; }
    DbSet<PayrollCalendar> PayrollCalendars { get; }
    DbSet<PayRun> PayRuns { get; }
    DbSet<Payslip> Payslips { get; }
    DbSet<ReviewCycle> ReviewCycles { get; }
    DbSet<PerformanceReview> PerformanceReviews { get; }
    DbSet<Goal> Goals { get; }
    DbSet<GoalReview> GoalReviews { get; }
    DbSet<JobPosting> JobPostings { get; }
    DbSet<Applicant> Applicants { get; }
    DbSet<Interview> Interviews { get; }
    DbSet<Document> Documents { get; }
    DbSet<Asset> Assets { get; }
    DbSet<Holiday> Holidays { get; }
    DbSet<Announcement> Announcements { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

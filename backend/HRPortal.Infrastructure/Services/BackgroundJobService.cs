using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Domain.Entities.Leave;
using HRPortal.Domain.Enums;

namespace HRPortal.Infrastructure.Services;

public class BackgroundJobService
{
    private readonly IHRPortalDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<BackgroundJobService> _logger;

    public BackgroundJobService(
        IHRPortalDbContext context,
        IEmailService emailService,
        ILogger<BackgroundJobService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task ProcessMonthlyLeaveAccrualsAsync()
    {
        try
        {
            _logger.LogInformation("Starting monthly leave accruals processing");

            var currentDate = DateTime.UtcNow;
            var employees = await _context.Employees
                .Where(e => e.Status == EmploymentStatus.Active)
                .ToListAsync();

            var leaveTypes = await _context.LeaveTypes
                .Where(lt => lt.IsAccrued && lt.IsActive)
                .ToListAsync();

            foreach (var employee in employees)
            {
                foreach (var leaveType in leaveTypes)
                {
                    var balance = await _context.LeaveBalances
                        .FirstOrDefaultAsync(lb => lb.EmployeeId == employee.Id 
                            && lb.LeaveTypeId == leaveType.Id 
                            && lb.Year == currentDate.Year);

                    if (balance != null)
                    {
                        var monthlyAccrual = leaveType.DefaultDays / 12.0m;
                        balance.AccruedToDate += monthlyAccrual;
                        balance.AvailableDays = Math.Min(balance.AccruedToDate - balance.UsedDays, leaveType.MaxDays);
                        balance.LastAccrualDate = currentDate;
                    }
                }
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Monthly leave accruals processing completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing monthly leave accruals");
            throw;
        }
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task SendLeaveReminderNotificationsAsync()
    {
        try
        {
            _logger.LogInformation("Sending leave reminder notifications");

            var upcomingLeaves = await _context.LeaveRequests
                .Include(lr => lr.Employee)
                .Include(lr => lr.LeaveType)
                .Where(lr => lr.Status == LeaveStatus.Approved 
                    && lr.StartDate.Date == DateTime.Today.AddDays(1))
                .ToListAsync();

            foreach (var leave in upcomingLeaves)
            {
                var subject = "Leave Reminder - Tomorrow";
                var body = $@"
                    <h2>Leave Reminder</h2>
                    <p>Dear {leave.Employee.FirstName},</p>
                    <p>This is a reminder that your {leave.LeaveType.Name} starts tomorrow ({leave.StartDate:MMM dd, yyyy}).</p>
                    <p>Duration: {leave.DaysRequested} days</p>
                    <p>End Date: {leave.EndDate:MMM dd, yyyy}</p>
                    <p>Have a great time off!</p>";

                await _emailService.SendEmailAsync(leave.Employee.Email, subject, body);
            }

            _logger.LogInformation($"Sent {upcomingLeaves.Count} leave reminder notifications");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending leave reminder notifications");
            throw;
        }
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task CleanupExpiredRefreshTokensAsync()
    {
        try
        {
            _logger.LogInformation("Cleaning up expired refresh tokens");

            var expiredTokens = await _context.RefreshTokens
                .Where(rt => rt.Expires < DateTime.UtcNow)
                .ToListAsync();

            _context.RefreshTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Cleaned up {expiredTokens.Count} expired refresh tokens");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up expired refresh tokens");
            throw;
        }
    }

    public static void ScheduleRecurringJobs()
    {
        // Monthly leave accruals - Run on the 1st of every month at 2 AM
        RecurringJob.AddOrUpdate<BackgroundJobService>(
            "monthly-leave-accruals",
            service => service.ProcessMonthlyLeaveAccrualsAsync(),
            "0 2 1 * *");

        // Daily leave reminders - Run every day at 9 AM
        RecurringJob.AddOrUpdate<BackgroundJobService>(
            "daily-leave-reminders",
            service => service.SendLeaveReminderNotificationsAsync(),
            "0 9 * * *");

        // Weekly token cleanup - Run every Sunday at 3 AM
        RecurringJob.AddOrUpdate<BackgroundJobService>(
            "weekly-token-cleanup",
            service => service.CleanupExpiredRefreshTokensAsync(),
            "0 3 * * 0");
    }
}

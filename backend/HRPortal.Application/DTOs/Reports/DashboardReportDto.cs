namespace HRPortal.Application.DTOs.Reports;

public class DashboardReportDto
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int PendingLeaveRequests { get; set; }
    public int PendingTimesheets { get; set; }
    public int UpcomingBirthdays { get; set; }
    public int PendingRecruitment { get; set; }
    public decimal MonthlyPayrollTotal { get; set; }
    public List<DepartmentSummaryDto> DepartmentSummaries { get; set; } = [];
    public List<RecentActivityDto> RecentActivities { get; set; } = [];
}

public class DepartmentSummaryDto
{
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public int PresentToday { get; set; }
    public int OnLeave { get; set; }
}

public class RecentActivityDto
{
    public string Activity { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Type { get; set; } = string.Empty;
}

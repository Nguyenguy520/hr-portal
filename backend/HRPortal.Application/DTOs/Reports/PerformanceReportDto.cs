namespace HRPortal.Application.DTOs.Reports;

public class PerformanceReportDto
{
    public string ReportTitle { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<EmployeePerformanceDto> EmployeePerformance { get; set; } = [];
    public PerformanceSummaryDto Summary { get; set; } = new();
}

public class EmployeePerformanceDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal AverageRating { get; set; }
    public int CompletedGoals { get; set; }
    public int TotalGoals { get; set; }
    public decimal GoalCompletionRate { get; set; }
}

public class PerformanceSummaryDto
{
    public int TotalEmployees { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalGoals { get; set; }
    public int CompletedGoals { get; set; }
    public decimal OverallGoalCompletionRate { get; set; }
}

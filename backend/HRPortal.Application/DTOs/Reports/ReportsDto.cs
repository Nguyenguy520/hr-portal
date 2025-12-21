namespace HRPortal.Application.DTOs.Reports;

public class AuditLogDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string? UserAgent { get; set; }
    public DateTime Timestamp { get; set; }
}

public class AttendanceReportDto
{
    public string ReportTitle { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<EmployeeAttendanceDto> EmployeeAttendance { get; set; } = [];
    public AttendanceSummaryDto Summary { get; set; } = new();
}

public class EmployeeAttendanceDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int TotalDays { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int LateDays { get; set; }
    public TimeSpan TotalHours { get; set; }
    public decimal AttendancePercentage { get; set; }
}

public class AttendanceSummaryDto
{
    public int TotalEmployees { get; set; }
    public decimal AverageAttendance { get; set; }
    public int TotalPresentDays { get; set; }
    public int TotalAbsentDays { get; set; }
    public TimeSpan TotalHours { get; set; }
}

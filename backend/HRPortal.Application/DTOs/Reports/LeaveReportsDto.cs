namespace HRPortal.Application.DTOs.Reports;

public class LeaveUtilizationReportDto
{
    public string ReportTitle { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string? DepartmentName { get; set; }
    public List<EmployeeLeaveUtilizationDto> EmployeeUtilization { get; set; } = [];
    public LeaveUtilizationSummaryDto Summary { get; set; } = new();
}

public class EmployeeLeaveUtilizationDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal TotalEntitlement { get; set; }
    public decimal TotalUsed { get; set; }
    public decimal Remaining { get; set; }
    public decimal UtilizationPercentage { get; set; }
}

public class LeaveUtilizationSummaryDto
{
    public int TotalEmployees { get; set; }
    public decimal AverageUtilization { get; set; }
    public decimal TotalEntitlement { get; set; }
    public decimal TotalUsed { get; set; }
    public decimal TotalRemaining { get; set; }
}

public class PayrollSummaryReportDto
{
    public int PayRunId { get; set; }
    public string PayRunNumber { get; set; } = string.Empty;
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public DateTime PayDate { get; set; }
    public int EmployeeCount { get; set; }
    public decimal TotalGrossPay { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }
    public List<PayrollEmployeeSummaryDto> EmployeeSummaries { get; set; } = [];
}

public class PayrollEmployeeSummaryDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal GrossPay { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetPay { get; set; }
}

public class PayRunReportDto
{
    public int Id { get; set; }
    public string PayRunNumber { get; set; } = string.Empty;
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public DateTime PayDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalGrossPay { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }
    public int EmployeeCount { get; set; }
}

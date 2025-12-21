using HRPortal.Domain.Enums;

namespace HRPortal.Application.DTOs.Payroll;

public class PayrollCalendarDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PayFrequency { get; set; } = string.Empty;
    public int PayDay { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PayRunDto
{
    public int Id { get; set; }
    public string PayRunNumber { get; set; } = string.Empty;
    public int PayrollCalendarId { get; set; }
    public string PayrollCalendarName { get; set; } = string.Empty;
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public DateTime PayDate { get; set; }
    public PayRunStatus Status { get; set; }
    public decimal TotalGrossPay { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }
    public int EmployeeCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PayslipDto
{
    public int Id { get; set; }
    public int PayRunId { get; set; }
    public string PayRunNumber { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; }
    public decimal Overtime { get; set; }
    public decimal GrossPay { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal SocialSecurityDeduction { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal NetPay { get; set; }
    public PayslipStatus Status { get; set; }
    public DateTime PayDate { get; set; }
}

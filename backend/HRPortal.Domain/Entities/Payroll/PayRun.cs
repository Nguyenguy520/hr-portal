using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Payroll;

public class PayRun : BaseEntity
{
    public string PayRunNumber { get; set; } = string.Empty;
    public int PayrollCalendarId { get; set; }
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public DateTime PayDate { get; set; }
    public PayRunStatus Status { get; set; } = PayRunStatus.Draft;
    public decimal TotalGrossPay { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }
    public int ProcessedBy { get; set; }
    public DateTime? ProcessedDate { get; set; }
    public int? ApprovedBy { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? Notes { get; set; }
    
    // Navigation Properties
    public PayrollCalendar PayrollCalendar { get; set; } = null!;
    public Employee ProcessedByEmployee { get; set; } = null!;
    public Employee? ApprovedByEmployee { get; set; }
    public ICollection<Payslip> Payslips { get; set; } = new List<Payslip>();
}

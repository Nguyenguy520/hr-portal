using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Payroll;

public class Payslip : BaseEntity
{
    public int PayRunId { get; set; }
    public int EmployeeId { get; set; }
    public string PayslipNumber { get; set; } = string.Empty;
    public DateTime PayPeriodStart { get; set; }
    public DateTime PayPeriodEnd { get; set; }
    public DateTime PayDate { get; set; }
    
    // Earnings
    public decimal BasicSalary { get; set; }
    public decimal HouseRentAllowance { get; set; }
    public decimal TransportAllowance { get; set; }
    public decimal MedicalAllowance { get; set; }
    public decimal OtherAllowances { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal LeaveEncashment { get; set; }
    public decimal Bonus { get; set; }
    public decimal GrossPay { get; set; }
    
    // Deductions
    public decimal IncomeTax { get; set; }
    public decimal ProvidentFund { get; set; }
    public decimal ProfessionalTax { get; set; }
    public decimal LoanDeduction { get; set; }
    public decimal LossOfPay { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }
    
    // Net Pay
    public decimal NetPay { get; set; }
    
    // Working Days
    public int TotalWorkingDays { get; set; }
    public int DaysWorked { get; set; }
    public int LeaveDays { get; set; }
    public decimal OvertimeHours { get; set; }
    
    // File
    public string? PdfFilePath { get; set; }
    public bool IsEmailSent { get; set; } = false;
    public DateTime? EmailSentDate { get; set; }
    
    // Navigation properties
    public PayRun PayRun { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
}

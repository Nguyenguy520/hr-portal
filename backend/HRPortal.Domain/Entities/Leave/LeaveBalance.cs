using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Leave;

public class LeaveBalance : BaseEntity
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public decimal AvailableDays { get; set; }
    public decimal AccruedToDate { get; set; }
    public decimal UsedDays { get; set; }
    public decimal CarriedForwardDays { get; set; }
    public int Year { get; set; }
    public DateTime? LastAccrualDate { get; set; }
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public LeaveType LeaveType { get; set; } = null!;
}

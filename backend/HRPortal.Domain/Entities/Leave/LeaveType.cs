using HRPortal.Domain.Common;

namespace HRPortal.Domain.Entities.Leave;

public class LeaveType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsAccrued { get; set; } = false;
    public decimal DefaultDays { get; set; }
    public decimal MaxDays { get; set; }
    public bool CarryForward { get; set; } = false;
    public decimal MaxCarryForwardDays { get; set; }
    public bool CanEncash { get; set; } = false;
    public decimal MaxEncashDays { get; set; }
    public bool RequiresApproval { get; set; } = true;
    public int MinDaysNotice { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public string? Color { get; set; } // For calendar display
    
    // Navigation properties
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}

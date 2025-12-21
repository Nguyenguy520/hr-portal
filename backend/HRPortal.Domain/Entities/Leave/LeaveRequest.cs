using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Leave;

public class LeaveRequest : BaseEntity
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal DaysRequested { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; } = LeaveStatus.Draft;
    public string? RejectionComment { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public bool IsHalfDay { get; set; } = false;
    public string? HalfDayPeriod { get; set; } // Morning/Afternoon
    public string? AttachmentPath { get; set; }
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public LeaveType LeaveType { get; set; } = null!;
    
    public bool IsOverlapping(DateTime startDate, DateTime endDate)
    {
        return StartDate <= endDate && EndDate >= startDate;
    }
}

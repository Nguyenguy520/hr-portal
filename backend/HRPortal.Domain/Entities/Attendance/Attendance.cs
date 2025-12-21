using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Attendance;

public class Attendance : BaseEntity
{
    public int EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public int? ShiftId { get; set; }
    public TimeSpan? CheckInTime { get; set; }
    public TimeSpan? CheckOutTime { get; set; }
    public AttendanceStatus Status { get; set; }
    public decimal WorkingHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public string? Remarks { get; set; }
    public string? Location { get; set; } // Work location for the day
    public bool IsManualEntry { get; set; } = false;
    public string? ApprovedBy { get; set; }
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public Shift? Shift { get; set; }
}

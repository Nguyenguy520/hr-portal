using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Timesheet;

public class Timesheet : BaseEntity
{
    public int EmployeeId { get; set; }
    public DateTime WeekStartDate { get; set; }
    public DateTime WeekEndDate { get; set; }
    public TimesheetStatus Status { get; set; } = TimesheetStatus.Draft;
    public decimal TotalHours { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? RejectionComment { get; set; }
    public bool IsLocked { get; set; } = false;
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public ICollection<TimesheetEntry> Entries { get; set; } = new List<TimesheetEntry>();
}


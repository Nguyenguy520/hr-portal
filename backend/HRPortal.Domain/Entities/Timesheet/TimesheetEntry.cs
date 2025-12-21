using HRPortal.Domain.Common;

namespace HRPortal.Domain.Entities.Timesheet;

public class TimesheetEntry : BaseEntity
{
    public int TimesheetId { get; set; }
    public DateTime Date { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string TaskDescription { get; set; } = string.Empty;
    public decimal Hours { get; set; }
    public bool IsBillable { get; set; } = true;
    public string? Notes { get; set; }
    
    // Navigation Properties
    public Timesheet Timesheet { get; set; } = null!;
}

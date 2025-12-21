using HRPortal.Domain.Enums;

namespace HRPortal.Application.DTOs.Timesheets;

public class TimesheetDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime WeekStartDate { get; set; }
    public DateTime WeekEndDate { get; set; }
    public TimesheetStatus Status { get; set; }
    public decimal TotalHours { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? RejectionComment { get; set; }
    public bool IsLocked { get; set; }
    public List<TimesheetEntryDto> Entries { get; set; } = [];
}

public class TimesheetEntryDto
{
    public int Id { get; set; }
    public int TimesheetId { get; set; }
    public DateTime Date { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string TaskDescription { get; set; } = string.Empty;
    public decimal Hours { get; set; }
    public bool IsBillable { get; set; }
    public string? Notes { get; set; }
}

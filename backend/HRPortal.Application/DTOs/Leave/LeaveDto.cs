using HRPortal.Domain.Enums;

namespace HRPortal.Application.DTOs.Leave;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal DaysRequested { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; }
    public string? RejectionComment { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? SubmittedDate { get; set; }
    public bool IsHalfDay { get; set; }
    public string? HalfDayPeriod { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateLeaveRequestRequest
{
    public int LeaveTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsHalfDay { get; set; } = false;
    public string? HalfDayPeriod { get; set; }
}

public class ApproveLeaveRequest
{
    public int Id { get; set; }
    public string? Comments { get; set; }
}

public class RejectLeaveRequest
{
    public int Id { get; set; }
    public string RejectionComment { get; set; } = string.Empty;
}

public class LeaveBalanceDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public decimal AvailableDays { get; set; }
    public decimal AccruedToDate { get; set; }
    public decimal UsedDays { get; set; }
    public decimal CarriedForwardDays { get; set; }
    public int Year { get; set; }
}

public class LeaveTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsAccrued { get; set; }
    public decimal DefaultDays { get; set; }
    public decimal MaxDays { get; set; }
    public bool CarryForward { get; set; }
    public decimal MaxCarryForwardDays { get; set; }
    public bool CanEncash { get; set; }
    public decimal MaxEncashDays { get; set; }
    public bool RequiresApproval { get; set; }
    public int MinDaysNotice { get; set; }
    public bool IsActive { get; set; }
    public string? Color { get; set; }
}

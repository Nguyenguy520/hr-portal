using HRPortal.Domain.Enums;

namespace HRPortal.Application.DTOs.Performance;

public class GoalDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int? ReviewCycleId { get; set; }
    public string? ReviewCycleName { get; set; }
    public DateTime DueDate { get; set; }
    public GoalType Type { get; set; }
    public GoalStatus Status { get; set; }
    public Priority Priority { get; set; }
    public decimal? Progress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReviewCycleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ReviewCycleStatus Status { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

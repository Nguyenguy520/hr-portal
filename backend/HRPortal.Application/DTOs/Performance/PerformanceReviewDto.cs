namespace HRPortal.Application.DTOs.Performance;

public class PerformanceReviewDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int ReviewCycleId { get; set; }
    public string ReviewCycleName { get; set; } = string.Empty;
    public DateTime ReviewDate { get; set; }
    public decimal OverallRating { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string Goals { get; set; } = string.Empty;
    public string Achievements { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

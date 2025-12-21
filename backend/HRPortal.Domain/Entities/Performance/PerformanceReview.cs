using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Performance;

public class PerformanceReview : BaseEntity
{
    public int EmployeeId { get; set; }
    public int ReviewCycleId { get; set; }
    public int? ReviewerId { get; set; }
    public string? SelfAssessment { get; set; }
    public string? ManagerFeedback { get; set; }
    public string? HrComments { get; set; }
    public int? OverallRating { get; set; } // 1-5 scale
    public DateTime? SelfAssessmentDate { get; set; }
    public DateTime? ManagerReviewDate { get; set; }
    public DateTime? HrReviewDate { get; set; }
    public bool IsCompleted { get; set; } = false;
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
    public Employee? Reviewer { get; set; }
    public ReviewCycle ReviewCycle { get; set; } = null!;
}

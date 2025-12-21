using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Performance;

public class ReviewCycle : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ReviewCycleStatus Status { get; set; } = ReviewCycleStatus.Planning;
    public bool IsActive { get; set; } = true;
    public DateTime? GoalSettingDeadline { get; set; }
    public DateTime? SelfReviewDeadline { get; set; }
    public DateTime? ManagerReviewDeadline { get; set; }
    public DateTime? HRReviewDeadline { get; set; }
    
    // Navigation Properties
    public ICollection<Goal> Goals { get; set; } = new List<Goal>();
    public ICollection<PerformanceReview> PerformanceReviews { get; set; } = new List<PerformanceReview>();
}

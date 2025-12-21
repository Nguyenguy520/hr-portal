using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Performance;

public class Goal : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public int ReviewCycleId { get; set; }
    public GoalType Type { get; set; }
    public Priority Priority { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public GoalStatus Status { get; set; } = GoalStatus.NotStarted;
    public int? Weight { get; set; } // Percentage weight in overall performance
    public string? SuccessCriteria { get; set; }
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
    public string? Notes { get; set; }
    
    // Navigation Properties
    public Employee Employee { get; set; } = null!;
    public ReviewCycle ReviewCycle { get; set; } = null!;
    public ICollection<GoalReview> GoalReviews { get; set; } = new List<GoalReview>();
}

public class GoalReview : BaseEntity
{
    public int GoalId { get; set; }
    public int ReviewerId { get; set; }
    public DateTime ReviewDate { get; set; }
    public decimal? Rating { get; set; } // 1-5 scale
    public string? Comments { get; set; }
    public GoalReviewStatus Status { get; set; } = GoalReviewStatus.InProgress;
    
    // Navigation Properties
    public Goal Goal { get; set; } = null!;
    public Employee Reviewer { get; set; } = null!;
}

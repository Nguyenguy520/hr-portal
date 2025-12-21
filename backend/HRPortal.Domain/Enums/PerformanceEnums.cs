namespace HRPortal.Domain.Enums;

public enum GoalType
{
    Individual = 0,
    Team = 1,
    Departmental = 2,
    Company = 3
}

public enum GoalStatus
{
    NotStarted = 0,
    InProgress = 1,
    OnTrack = 2,
    AtRisk = 3,
    Completed = 4,
    Cancelled = 5
}

public enum GoalReviewStatus
{
    NotStarted = 0,
    InProgress = 1,
    Completed = 2
}

public enum Priority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}

public enum ReviewCycleStatus
{
    Planning = 0,
    GoalSetting = 1,
    InProgress = 2,
    ManagerReview = 3,
    HRReview = 4,
    Completed = 5,
    Cancelled = 6
}

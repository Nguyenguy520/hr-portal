namespace HRPortal.Domain.Enums;

public enum ApplicationStatus
{
    Applied = 0,
    Screening = 1,
    Interview = 2,
    TechnicalTest = 3,
    Reference = 4,
    Offer = 5,
    Hired = 6,
    Rejected = 7,
    Withdrawn = 8
}

public enum InterviewType
{
    Phone = 0,
    Video = 1,
    InPerson = 2,
    Technical = 3,
    Panel = 4,
    Final = 5
}

public enum InterviewStatus
{
    Scheduled = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3,
    Rescheduled = 4
}

public enum JobPostingStatus
{
    Draft = 0,
    Published = 1,
    Paused = 2,
    Closed = 3,
    Cancelled = 4
}

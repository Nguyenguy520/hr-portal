using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Recruitment;

public class Interview : BaseEntity
{
    public int ApplicantId { get; set; }
    public int InterviewerId { get; set; }
    public DateTime ScheduledDate { get; set; }
    public TimeSpan Duration { get; set; }
    public InterviewType Type { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string? Notes { get; set; }
    public decimal? Rating { get; set; } // 1-5 scale
    public string? Feedback { get; set; }
    
    // Navigation Properties
    public Applicant Applicant { get; set; } = null!;
}

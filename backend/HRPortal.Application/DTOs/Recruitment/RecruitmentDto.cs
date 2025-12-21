using HRPortal.Domain.Enums;

namespace HRPortal.Application.DTOs.Recruitment;

public class ApplicantDto
{
    public int Id { get; set; }
    public int JobPostingId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string? ResumePath { get; set; }
    public string? CoverLetter { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? CurrentCompany { get; set; }
    public string? CurrentPosition { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}

public class InterviewDto
{
    public int Id { get; set; }
    public int ApplicantId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public int InterviewerId { get; set; }
    public string InterviewerName { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public TimeSpan Duration { get; set; }
    public InterviewType Type { get; set; }
    public InterviewStatus Status { get; set; }
    public string? Location { get; set; }
    public string? MeetingLink { get; set; }
    public string? Notes { get; set; }
    public decimal? Rating { get; set; }
    public string? Feedback { get; set; }
}

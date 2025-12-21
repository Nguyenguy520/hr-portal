using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Recruitment;

public class Applicant : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ResumeUrl { get; set; }
    public string? CoverLetterUrl { get; set; }
    public int JobPostingId { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    
    // Navigation Properties
    public JobPosting JobPosting { get; set; } = null!;
    public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
    
    public string FullName => $"{FirstName} {LastName}";
}


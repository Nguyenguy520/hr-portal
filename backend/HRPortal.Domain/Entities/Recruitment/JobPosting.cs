using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Recruitment;

public class JobPosting : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int JobTitleId { get; set; }
    public int? LocationId { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public DateTime PostedDate { get; set; }
    public DateTime? ClosingDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int Vacancies { get; set; } = 1;
    public string? PostedBy { get; set; }
    
    // Navigation properties
    public Department Department { get; set; } = null!;
    public JobTitle JobTitle { get; set; } = null!;
    public Location? Location { get; set; }
    public ICollection<Applicant> Applicants { get; set; } = new List<Applicant>();
}


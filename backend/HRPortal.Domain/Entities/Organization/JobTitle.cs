using HRPortal.Domain.Common;

namespace HRPortal.Domain.Entities.Organization;

public class JobTitle : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public int Level { get; set; } // Job level/grade
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

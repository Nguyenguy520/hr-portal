using HRPortal.Domain.Common;

namespace HRPortal.Domain.Entities.Organization;

public class Shift : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int WorkingHours { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

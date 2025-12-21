using HRPortal.Domain.Common;

namespace HRPortal.Domain.Entities.Organization;

public class Location : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? TimeZone { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

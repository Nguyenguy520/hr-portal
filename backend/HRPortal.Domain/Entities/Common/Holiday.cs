using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Common;

public class Holiday : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public bool IsRecurring { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int? LocationId { get; set; }
    
    // Navigation properties
    public Location? Location { get; set; }
}

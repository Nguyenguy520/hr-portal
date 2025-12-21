using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;

namespace HRPortal.Domain.Entities.Payroll;

public class PayrollCalendar : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty; // Monthly, Biweekly, Weekly
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<PayRun> PayRuns { get; set; } = new List<PayRun>();
}

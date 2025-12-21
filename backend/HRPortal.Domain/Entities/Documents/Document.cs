using HRPortal.Domain.Common;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Documents;

public class Document : BaseEntity
{
    public int EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DocumentType { get; set; } = string.Empty; // ID Proof, Contract, Certificate, etc.
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadDate { get; set; }
    public string UploadedBy { get; set; } = string.Empty;
    public DateTime? ExpiryDate { get; set; }
    public bool IsConfidential { get; set; } = false;
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public Employee Employee { get; set; } = null!;
}


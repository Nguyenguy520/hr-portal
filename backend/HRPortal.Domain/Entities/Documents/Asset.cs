using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Domain.Entities.Documents;

public class Asset : BaseEntity
{
    public string AssetNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public AssetType Type { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public DateTime? WarrantyExpiry { get; set; }
    public AssetStatus Status { get; set; } = AssetStatus.Available;
    public int? AssignedToEmployeeId { get; set; }
    public DateTime? AssignedDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string? Notes { get; set; }
    
    // Navigation Properties
    public Employee? AssignedToEmployee { get; set; }
}

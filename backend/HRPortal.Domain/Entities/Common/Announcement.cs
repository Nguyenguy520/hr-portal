using HRPortal.Domain.Common;

namespace HRPortal.Domain.Entities.Common;

public class Announcement : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public DateTime PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool IsPinned { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public string PublishedBy { get; set; } = string.Empty;
    public string? TargetRoles { get; set; } // JSON array of roles
    public string? TargetDepartments { get; set; } // JSON array of department IDs
    public int Priority { get; set; } = 1; // 1-5 scale
    public string? AttachmentPath { get; set; }
}


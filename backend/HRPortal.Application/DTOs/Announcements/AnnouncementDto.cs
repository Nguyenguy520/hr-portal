namespace HRPortal.Application.DTOs.Announcements;

public class AnnouncementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public DateTime PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool IsPinned { get; set; }
    public bool IsActive { get; set; }
    public string PublishedBy { get; set; } = string.Empty;
    public string? TargetRoles { get; set; }
    public string? TargetDepartments { get; set; }
    public int Priority { get; set; }
    public string? AttachmentPath { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

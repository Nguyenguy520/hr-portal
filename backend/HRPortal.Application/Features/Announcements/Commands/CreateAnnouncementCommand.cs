using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Announcements.Commands;

public record CreateAnnouncementCommand(
    string Title,
    string Content,
    string? Summary,
    DateTime PublishDate,
    DateTime? ExpiryDate,
    bool IsPinned,
    string? TargetRoles,
    string? TargetDepartments,
    int Priority,
    string? AttachmentPath
) : IRequest<Result<int>>;

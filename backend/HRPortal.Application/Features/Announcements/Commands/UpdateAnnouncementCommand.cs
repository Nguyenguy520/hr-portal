using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Announcements.Commands;

public record UpdateAnnouncementCommand(
    int Id,
    string Title,
    string Content,
    string? Summary,
    DateTime? ExpiryDate,
    bool IsPinned,
    string? TargetRoles,
    string? TargetDepartments,
    int Priority
) : IRequest<Result>;

public record DeleteAnnouncementCommand(int Id) : IRequest<Result>;

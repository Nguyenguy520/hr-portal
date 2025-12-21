using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Announcements;

namespace HRPortal.Application.Features.Announcements.Queries;

public record GetAnnouncementsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    bool? IsPinned = null,
    bool? IsActive = null
) : IRequest<Result<List<AnnouncementDto>>>;

public record GetAnnouncementByIdQuery(int Id) : IRequest<Result<AnnouncementDto>>;

using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Announcements.Commands;

public sealed record UnpinAnnouncementCommand(int Id) : IRequest<Result>;

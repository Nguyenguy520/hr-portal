using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Announcements.Commands;

public sealed record PinAnnouncementCommand(int Id) : IRequest<Result>;

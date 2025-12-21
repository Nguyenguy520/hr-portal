using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Recruitment.Commands;

public record UpdateInterviewCommand(
    int Id,
    DateTime ScheduledDate,
    TimeSpan Duration,
    string? Location,
    string? MeetingLink,
    string? Notes
) : IRequest<Result>;

using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record CreateShiftCommand(
    string Name,
    TimeSpan StartTime,
    TimeSpan EndTime,
    decimal WorkingHours
) : IRequest<Result<int>>;

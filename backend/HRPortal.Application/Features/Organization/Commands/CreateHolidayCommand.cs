using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record CreateHolidayCommand(
    string Name,
    DateTime Date,
    string? Description
) : IRequest<Result<int>>;

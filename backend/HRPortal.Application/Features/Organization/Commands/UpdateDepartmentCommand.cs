using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record UpdateDepartmentCommand(
    int Id,
    string Name,
    string? Description,
    int? ManagerId
) : IRequest<Result>;

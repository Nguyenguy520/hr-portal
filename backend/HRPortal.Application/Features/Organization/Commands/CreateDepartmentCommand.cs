using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record CreateDepartmentCommand(
    string Name,
    string? Description,
    int? ManagerId
) : IRequest<Result<int>>;


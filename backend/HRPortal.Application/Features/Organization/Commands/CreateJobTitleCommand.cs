using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record CreateJobTitleCommand(
    string Title,
    string? Description,
    int? DepartmentId,
    decimal? MinSalary,
    decimal? MaxSalary
) : IRequest<Result<int>>;

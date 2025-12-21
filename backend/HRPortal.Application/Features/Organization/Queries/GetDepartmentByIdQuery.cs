using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Organization;

namespace HRPortal.Application.Features.Organization.Queries;

public record GetDepartmentByIdQuery(int Id) : IRequest<Result<DepartmentDto>>;

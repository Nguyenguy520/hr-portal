using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record DeleteDepartmentCommand(int Id) : IRequest<Result>;

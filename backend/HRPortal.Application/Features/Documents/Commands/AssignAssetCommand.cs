using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Documents.Commands;

public record AssignAssetCommand(
    int Id,
    int EmployeeId,
    string? Notes
) : IRequest<Result>;

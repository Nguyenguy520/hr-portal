using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Documents.Commands;

public record ReturnAssetCommand(
    int Id,
    string? Condition,
    string? Notes
) : IRequest<Result>;

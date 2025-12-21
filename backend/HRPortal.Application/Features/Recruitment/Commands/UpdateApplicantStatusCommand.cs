using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Recruitment.Commands;

public record UpdateApplicantStatusCommand(
    int Id,
    string Status,
    string? Notes
) : IRequest<Result>;

//public record UpdateJobPostingCommand(
//    int Id,
//    string Title,
//    string Description,
//    string Requirements,
//    bool IsActive
//) : IRequest<Result>;

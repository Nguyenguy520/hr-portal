using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Recruitment.Commands;

public record CreateApplicantCommand(
    int JobPostingId,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string? ResumePath,
    string? CoverLetter,
    decimal? ExpectedSalary
) : IRequest<Result<int>>;

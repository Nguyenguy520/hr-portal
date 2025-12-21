using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Recruitment;

namespace HRPortal.Application.Features.Recruitment.Queries;

public record GetApplicantsQuery(
    int? JobPostingId = null,
    string? Status = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<List<ApplicantDto>>>;

public record GetInterviewsQuery(
    int? ApplicantId = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null
) : IRequest<Result<List<InterviewDto>>>;

using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Recruitment;

namespace HRPortal.Application.Features.Recruitment.Queries;

public record GetJobPostingsQuery(
    int? DepartmentId = null,
    bool? IsActive = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<List<JobPostingDto>>>;

//public record GetJobPostingByIdQuery(int Id) : IRequest<Result<JobPostingDto>>;

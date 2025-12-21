using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Recruitment;

namespace HRPortal.Application.Features.Recruitment.Queries;

public record GetJobPostingByIdQuery(int Id) : IRequest<Result<JobPostingDto>>;

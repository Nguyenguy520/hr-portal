using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Recruitment.Commands;

public record CreateJobPostingCommand(
    string Title,
    string Description,
    string Requirements,
    int DepartmentId,
    int JobTitleId,
    int? LocationId,
    decimal? MinSalary,
    decimal? MaxSalary,
    DateTime? ClosingDate,
    int Vacancies
) : IRequest<Result<int>>;

public record UpdateJobPostingCommand(
    int Id,
    string Title,
    string Description,
    string Requirements,
    int DepartmentId,
    int JobTitleId,
    int? LocationId,
    decimal? MinSalary,
    decimal? MaxSalary,
    DateTime? ClosingDate,
    int Vacancies,
    bool IsActive
) : IRequest<Result>;

public record ScheduleInterviewCommand(
    int ApplicantId,
    int InterviewerId,
    DateTime ScheduledDate,
    TimeSpan Duration,
    string Type,
    string? Location,
    string? MeetingLink
) : IRequest<Result<int>>;


using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Performance;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.Application.Features.Performance.Queries;

public record GetPerformanceReviewsQuery(
    int? EmployeeId = null,
    int? ReviewCycleId = null,
    int? Year = null
) : IRequest<Result<List<PerformanceReviewDto>>>;

public record GetPerformanceReviewByIdQuery(int Id) : IRequest<Result<PerformanceReviewDto>>;

public class GetPerformanceReviewsQueryHandler : IRequestHandler<GetPerformanceReviewsQuery, Result<List<PerformanceReviewDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetPerformanceReviewsQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<PerformanceReviewDto>>> Handle(GetPerformanceReviewsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.PerformanceReviews
            .Include(r => r.Employee)
            .Include(r => r.ReviewCycle)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(r => r.EmployeeId == request.EmployeeId.Value);

        if (request.ReviewCycleId.HasValue)
            query = query.Where(r => r.ReviewCycleId == request.ReviewCycleId.Value);

        if (request.Year.HasValue)
            query = query.Where(r => r.ManagerReviewDate.HasValue && r.ManagerReviewDate.Value.Year == request.Year.Value);

        var items = await query
            .OrderByDescending(r => r.ManagerReviewDate)
            .Select(r => new PerformanceReviewDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.Employee.FullName,
                ReviewCycleId = r.ReviewCycleId,
                ReviewCycleName = r.ReviewCycle.Name,
                ReviewDate = r.ManagerReviewDate ?? r.CreatedAt,
                OverallRating = r.OverallRating ?? 0,
                Comments = r.ManagerFeedback ?? string.Empty,
                Goals = r.SelfAssessment ?? string.Empty,
                Achievements = r.HrComments ?? string.Empty,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<List<PerformanceReviewDto>>.Success(items);
    }
}

public class GetPerformanceReviewByIdQueryHandler : IRequestHandler<GetPerformanceReviewByIdQuery, Result<PerformanceReviewDto>>
{
    private readonly IHRPortalDbContext _context;

    public GetPerformanceReviewByIdQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PerformanceReviewDto>> Handle(GetPerformanceReviewByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.PerformanceReviews
            .Include(r => r.Employee)
            .Include(r => r.ReviewCycle)
            .Where(r => r.Id == request.Id)
            .Select(r => new PerformanceReviewDto
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.Employee.FullName,
                ReviewCycleId = r.ReviewCycleId,
                ReviewCycleName = r.ReviewCycle.Name,
                ReviewDate = r.ManagerReviewDate ?? r.CreatedAt,
                OverallRating = r.OverallRating ?? 0,
                Comments = r.ManagerFeedback ?? string.Empty,
                Goals = r.SelfAssessment ?? string.Empty,
                Achievements = r.HrComments ?? string.Empty,
                CreatedAt = r.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (item == null) return Result<PerformanceReviewDto>.Failure("Performance review not found.");
        return Result<PerformanceReviewDto>.Success(item);
    }
}

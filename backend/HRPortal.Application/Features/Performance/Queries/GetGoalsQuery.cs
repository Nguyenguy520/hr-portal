using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Performance;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Performance.Queries;

public record GetGoalsQuery(
    int? EmployeeId = null,
    int? ReviewCycleId = null,
    string? Status = null
) : IRequest<Result<List<GoalDto>>>;

public class GetGoalsQueryHandler : IRequestHandler<GetGoalsQuery, Result<List<GoalDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetGoalsQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<GoalDto>>> Handle(GetGoalsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Goals
            .Include(g => g.Employee)
            .Include(g => g.ReviewCycle)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(g => g.EmployeeId == request.EmployeeId.Value);

        if (request.ReviewCycleId.HasValue)
            query = query.Where(g => g.ReviewCycleId == request.ReviewCycleId.Value);

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<GoalStatus>(request.Status, true, out var status))
            query = query.Where(g => g.Status == status);

        var items = await query
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new GoalDto
            {
                Id = g.Id,
                Title = g.Title,
                Description = g.Description,
                EmployeeId = g.EmployeeId,
                EmployeeName = g.Employee.FullName,
                ReviewCycleId = g.ReviewCycleId,
                ReviewCycleName = g.ReviewCycle.Name,
                DueDate = g.DueDate,
                Type = g.Type,
                Status = g.Status,
                Priority = g.Priority,
                Progress = g.TargetValue.HasValue && g.TargetValue.Value > 0 && g.ActualValue.HasValue
                    ? Math.Clamp((g.ActualValue.Value / g.TargetValue.Value) * 100m, 0m, 100m)
                    : null,
                CreatedAt = g.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<List<GoalDto>>.Success(items);
    }
}

using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Performance;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.Application.Features.Performance.Queries;

public record GetReviewCyclesQuery() : IRequest<Result<List<ReviewCycleDto>>>;

public class GetReviewCyclesQueryHandler : IRequestHandler<GetReviewCyclesQuery, Result<List<ReviewCycleDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetReviewCyclesQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ReviewCycleDto>>> Handle(GetReviewCyclesQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.ReviewCycles
            .OrderByDescending(rc => rc.StartDate)
            .Select(rc => new ReviewCycleDto
            {
                Id = rc.Id,
                Name = rc.Name,
                Description = rc.Description,
                StartDate = rc.StartDate,
                EndDate = rc.EndDate,
                Status = rc.Status,
                IsActive = rc.IsActive,
                CreatedAt = rc.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<List<ReviewCycleDto>>.Success(items);
    }
}

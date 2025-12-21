using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Entities.Performance;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Performance.Commands;

public record CreatePerformanceReviewCommand(
    int EmployeeId,
    int ReviewCycleId,
    DateTime ReviewDate,
    decimal OverallRating,
    string Comments,
    string Goals,
    string Achievements
) : IRequest<Result<int>>;

public class CreatePerformanceReviewCommandValidator : AbstractValidator<CreatePerformanceReviewCommand>
{
    public CreatePerformanceReviewCommandValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.ReviewCycleId).GreaterThan(0);
        RuleFor(x => x.ReviewDate).NotEmpty();
        RuleFor(x => x.OverallRating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comments).MaximumLength(2000);
        RuleFor(x => x.Goals).MaximumLength(2000);
        RuleFor(x => x.Achievements).MaximumLength(2000);
    }
}

public class CreatePerformanceReviewCommandHandler : IRequestHandler<CreatePerformanceReviewCommand, Result<int>>
{
    private readonly IHRPortalDbContext _context;

    public CreatePerformanceReviewCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(CreatePerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId && e.Status == EmploymentStatus.Active, cancellationToken);
        if (!employeeExists) return Result<int>.Failure("Invalid or inactive employee.");

        var reviewCycleExists = await _context.ReviewCycles.AnyAsync(rc => rc.Id == request.ReviewCycleId && rc.IsActive, cancellationToken);
        if (!reviewCycleExists) return Result<int>.Failure("Invalid review cycle.");

        var review = new PerformanceReview
        {
            EmployeeId = request.EmployeeId,
            ReviewCycleId = request.ReviewCycleId,
            ManagerFeedback = request.Comments,
            OverallRating = (int)Math.Round(request.OverallRating, 0),
            HrComments = request.Achievements,
            SelfAssessment = request.Goals,
            ManagerReviewDate = request.ReviewDate,
            IsCompleted = false
        };

        _context.PerformanceReviews.Add(review);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(review.Id);
    }
}

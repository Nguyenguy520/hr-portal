using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.Application.Features.Performance.Commands;

public record SubmitPerformanceReviewCommand(
    int Id,
    string Comments,
    decimal OverallRating
) : IRequest<Result>;

public class SubmitPerformanceReviewCommandValidator : AbstractValidator<SubmitPerformanceReviewCommand>
{
    public SubmitPerformanceReviewCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.OverallRating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comments).MaximumLength(2000);
    }
}

public class SubmitPerformanceReviewCommandHandler : IRequestHandler<SubmitPerformanceReviewCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public SubmitPerformanceReviewCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(SubmitPerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        var review = await _context.PerformanceReviews
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (review == null)
            return Result.Failure("Performance review not found.");

        review.ManagerFeedback = request.Comments;
        review.OverallRating = (int)Math.Round(request.OverallRating, 0);
        review.ManagerReviewDate ??= DateTime.UtcNow;
        review.IsCompleted = true;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

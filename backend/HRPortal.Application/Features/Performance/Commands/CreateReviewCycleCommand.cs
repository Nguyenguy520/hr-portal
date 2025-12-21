using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Domain.Entities.Performance;

namespace HRPortal.Application.Features.Performance.Commands;

public record CreateReviewCycleCommand(
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    string ReviewType
) : IRequest<Result<int>>;

public class CreateReviewCycleCommandValidator : AbstractValidator<CreateReviewCycleCommand>
{
    public CreateReviewCycleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThan(x => x.StartDate);
        RuleFor(x => x.ReviewType).NotEmpty();
    }
}

public class CreateReviewCycleCommandHandler : IRequestHandler<CreateReviewCycleCommand, Result<int>>
{
    private readonly IHRPortalDbContext _context;

    public CreateReviewCycleCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(CreateReviewCycleCommand request, CancellationToken cancellationToken)
    {
        var cycle = new ReviewCycle
        {
            Name = request.Name,
            Description = request.ReviewType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = true
        };

        _context.ReviewCycles.Add(cycle);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(cycle.Id);
    }
}

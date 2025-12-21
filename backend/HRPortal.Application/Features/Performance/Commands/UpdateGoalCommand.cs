using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Performance.Commands;

public record UpdateGoalCommand(
    int Id,
    string Title,
    string Description,
    DateTime TargetDate,
    string Status
) : IRequest<Result>;

public class UpdateGoalCommandValidator : AbstractValidator<UpdateGoalCommand>
{
    public UpdateGoalCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
    }
}

public class UpdateGoalCommandHandler : IRequestHandler<UpdateGoalCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public UpdateGoalCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateGoalCommand request, CancellationToken cancellationToken)
    {
        var goal = await _context.Goals.FirstOrDefaultAsync(g => g.Id == request.Id, cancellationToken);
        if (goal == null)
            return Result.Failure("Goal not found.");

        if (!Enum.TryParse<GoalStatus>(request.Status, true, out var status))
            return Result.Failure("Invalid status.");

        goal.Title = request.Title;
        goal.Description = request.Description;
        goal.DueDate = request.TargetDate; // mapping: TargetDate maps to DueDate
        goal.Status = status;
        goal.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Entities.Performance;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Performance.Commands;

public record CreateGoalCommand(
    string Title,
    string Description,
    int EmployeeId,
    int? ReviewCycleId,
    DateTime DueDate,
    string GoalType,
    string Priority
) : IRequest<Result<int>>;

public class CreateGoalCommandValidator : AbstractValidator<CreateGoalCommand>
{
    public CreateGoalCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.DueDate).GreaterThan(DateTime.UtcNow.Date);
        RuleFor(x => x.GoalType).NotEmpty();
        RuleFor(x => x.Priority).NotEmpty();
    }
}

public class CreateGoalCommandHandler : IRequestHandler<CreateGoalCommand, Result<int>>
{
    private readonly IHRPortalDbContext _context;

    public CreateGoalCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(CreateGoalCommand request, CancellationToken cancellationToken)
    {
        // Validate employee exists
        var employeeExists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId && e.Status == EmploymentStatus.Active, cancellationToken);
        if (!employeeExists)
            return Result<int>.Failure("Invalid or inactive employee.");

        // Validate review cycle if provided
        if (request.ReviewCycleId.HasValue)
        {
            var rcExists = await _context.ReviewCycles.AnyAsync(r => r.Id == request.ReviewCycleId.Value && r.IsActive, cancellationToken);
            if (!rcExists)
                return Result<int>.Failure("Invalid review cycle.");
        }

        if (!Enum.TryParse<GoalType>(request.GoalType, true, out var goalType))
            return Result<int>.Failure("Invalid goal type.");

        if (!Enum.TryParse<Priority>(request.Priority, true, out var priority))
            return Result<int>.Failure("Invalid priority.");

        var goal = new Goal
        {
            Title = request.Title,
            Description = request.Description,
            EmployeeId = request.EmployeeId,
            ReviewCycleId = request.ReviewCycleId ?? 0,
            StartDate = DateTime.UtcNow.Date,
            DueDate = request.DueDate,
            Type = goalType,
            Priority = priority,
            Status = GoalStatus.NotStarted
        };

        _context.Goals.Add(goal);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(goal.Id);
    }
}

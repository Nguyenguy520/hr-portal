using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Timesheets.Commands;

public record UpdateTimesheetCommand(
    int Id,
    decimal TotalHours,
    string? Notes
) : IRequest<Result>;

public class UpdateTimesheetCommandValidator : AbstractValidator<UpdateTimesheetCommand>
{
    public UpdateTimesheetCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.TotalHours)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(168) // Max hours in a week
            .WithMessage("Total hours must be between 0 and 168.");
    }
}

public class UpdateTimesheetCommandHandler : IRequestHandler<UpdateTimesheetCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public UpdateTimesheetCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateTimesheetCommand request, CancellationToken cancellationToken)
    {
        var timesheet = await _context.Timesheets
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (timesheet == null)
            return Result.Failure("Timesheet not found.");

        if (timesheet.IsLocked)
            return Result.Failure("Timesheet is locked and cannot be modified.");

        // Only allow edits in Draft or Rejected state
        if (timesheet.Status != TimesheetStatus.Draft && timesheet.Status != TimesheetStatus.Rejected)
            return Result.Failure("Only draft or rejected timesheets can be updated.");

        // Update allowed fields
        timesheet.TotalHours = request.TotalHours;
        timesheet.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

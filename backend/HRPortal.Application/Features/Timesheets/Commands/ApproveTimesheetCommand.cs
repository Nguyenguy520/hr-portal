using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Timesheets.Commands;

public record ApproveTimesheetCommand(int Id) : IRequest<Result>;

public class ApproveTimesheetCommandValidator : AbstractValidator<ApproveTimesheetCommand>
{
    public ApproveTimesheetCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

public class ApproveTimesheetCommandHandler : IRequestHandler<ApproveTimesheetCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public ApproveTimesheetCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ApproveTimesheetCommand request, CancellationToken cancellationToken)
    {
        var timesheet = await _context.Timesheets
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (timesheet == null)
            return Result.Failure("Timesheet not found.");

        if (timesheet.Status != TimesheetStatus.Submitted)
            return Result.Failure("Only submitted timesheets can be approved.");

        timesheet.Status = TimesheetStatus.Approved;
        timesheet.ApprovedDate = DateTime.UtcNow;
        timesheet.ApprovedBy = "Current User"; // TODO: Replace with current user
        timesheet.IsLocked = true;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

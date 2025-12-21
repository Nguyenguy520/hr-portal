using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Timesheets.Commands;

public record SubmitTimesheetCommand(int Id) : IRequest<Result>;

public record RejectTimesheetCommand(
    int Id,
    string Reason
) : IRequest<Result>;

public class SubmitTimesheetCommandValidator : AbstractValidator<SubmitTimesheetCommand>
{
    public SubmitTimesheetCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}

public class RejectTimesheetCommandValidator : AbstractValidator<RejectTimesheetCommand>
{
    public RejectTimesheetCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public class SubmitTimesheetCommandHandler : IRequestHandler<SubmitTimesheetCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public SubmitTimesheetCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(SubmitTimesheetCommand request, CancellationToken cancellationToken)
    {
        var ts = await _context.Timesheets.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (ts == null) return Result.Failure("Timesheet not found.");

        if (ts.IsLocked)
            return Result.Failure("Timesheet is locked and cannot be submitted.");

        if (ts.Status != TimesheetStatus.Draft && ts.Status != TimesheetStatus.Rejected)
            return Result.Failure("Only draft or rejected timesheets can be submitted.");

        ts.Status = TimesheetStatus.Submitted;
        ts.SubmittedDate = DateTime.UtcNow;
        ts.RejectionComment = null;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

public class RejectTimesheetCommandHandler : IRequestHandler<RejectTimesheetCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public RejectTimesheetCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RejectTimesheetCommand request, CancellationToken cancellationToken)
    {
        var ts = await _context.Timesheets.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (ts == null) return Result.Failure("Timesheet not found.");

        if (ts.Status != TimesheetStatus.Submitted)
            return Result.Failure("Only submitted timesheets can be rejected.");

        ts.Status = TimesheetStatus.Rejected;
        ts.RejectionComment = request.Reason;
        ts.ApprovedBy = null;
        ts.ApprovedDate = null;
        ts.IsLocked = false; // remain editable after rejection

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

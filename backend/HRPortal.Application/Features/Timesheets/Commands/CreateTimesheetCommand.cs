using MediatR;
using HRPortal.Application.Common.Models;
using FluentValidation;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Entities.Timesheet;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Timesheets.Commands;

public record CreateTimesheetCommand(
    int EmployeeId,
    DateTime WeekStartDate,
    DateTime WeekEndDate
) : IRequest<Result<int>>;

public class CreateTimesheetCommandValidator : AbstractValidator<CreateTimesheetCommand>
{
    public CreateTimesheetCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0);

        RuleFor(x => x.WeekStartDate)
            .NotEmpty();

        RuleFor(x => x)
            .Must(c => c.WeekEndDate >= c.WeekStartDate)
            .WithMessage("Week end date must be on or after start date.")
            .Must(c => (c.WeekEndDate - c.WeekStartDate).TotalDays == 6)
            .WithMessage("Timesheet must cover a 7-day week (start to end inclusive).");
    }
}

public class CreateTimesheetCommandHandler : IRequestHandler<CreateTimesheetCommand, Result<int>>
{
    private readonly IHRPortalDbContext _context;

    public CreateTimesheetCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(CreateTimesheetCommand request, CancellationToken cancellationToken)
    {
        // Ensure employee exists and is active
        var employeeExists = await _context.Employees
            .AnyAsync(e => e.Id == request.EmployeeId && e.Status == EmploymentStatus.Active, cancellationToken);
        if (!employeeExists)
            return Result<int>.Failure("Invalid or inactive employee.");

        // Prevent duplicates for the same week
        var duplicateExists = await _context.Timesheets
            .AnyAsync(t => t.EmployeeId == request.EmployeeId
                        && t.WeekStartDate == request.WeekStartDate
                        && t.WeekEndDate == request.WeekEndDate, cancellationToken);
        if (duplicateExists)
            return Result<int>.Failure("A timesheet already exists for this employee and week.");

        var timesheet = new Timesheet
        {
            EmployeeId = request.EmployeeId,
            WeekStartDate = request.WeekStartDate,
            WeekEndDate = request.WeekEndDate,
            TotalHours = 0,
        };

        _context.Timesheets.Add(timesheet);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(timesheet.Id);
    }
}

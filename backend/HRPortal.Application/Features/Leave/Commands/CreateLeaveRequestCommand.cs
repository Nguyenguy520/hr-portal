using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Leave;
using HRPortal.Domain.Entities.Leave;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Leave.Commands;

public class CreateLeaveRequestCommand : IRequest<Result<int>>
{
    public int EmployeeId { get; set; }
    public CreateLeaveRequestRequest Request { get; set; } = null!;
}

public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
{
    public CreateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.Request.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Start date cannot be in the past.");

        RuleFor(x => x.Request.EndDate)
            .NotEmpty().WithMessage("End date is required.")
            .GreaterThanOrEqualTo(x => x.Request.StartDate).WithMessage("End date must be after start date.");

        RuleFor(x => x.Request.Reason)
            .NotEmpty().WithMessage("Reason is required.")
            .MaximumLength(500).WithMessage("Reason must not exceed 500 characters.");

        RuleFor(x => x.Request.LeaveTypeId)
            .GreaterThan(0).WithMessage("Leave type is required.");
    }
}

public class CreateLeaveRequestCommandHandler : IRequestHandler<CreateLeaveRequestCommand, Result<int>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public CreateLeaveRequestCommandHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<int>> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        // Validate employee exists
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.Status == EmploymentStatus.Active, cancellationToken);
        
        if (employee == null)
            return Result<int>.Failure("Employee not found.");

        // Validate leave type exists
        var leaveType = await _context.LeaveTypes
            .FirstOrDefaultAsync(lt => lt.Id == request.Request.LeaveTypeId && lt.IsActive, cancellationToken);
        
        if (leaveType == null)
            return Result<int>.Failure("Invalid leave type.");

        // Calculate working days (excluding weekends)
        var daysRequested = CalculateWorkingDays(request.Request.StartDate, request.Request.EndDate);
        if (request.Request.IsHalfDay)
            daysRequested = 0.5m;

        // Check for overlapping leave requests
        var hasOverlapping = await _context.LeaveRequests
            .AnyAsync(lr => lr.EmployeeId == request.EmployeeId 
                && lr.Status == LeaveStatus.Approved
                && lr.StartDate <= request.Request.EndDate 
                && lr.EndDate >= request.Request.StartDate, cancellationToken);

        if (hasOverlapping)
            return Result<int>.Failure("Leave request overlaps with existing approved leave.");

        // Check leave balance if leave type requires it
        if (leaveType.RequiresApproval)
        {
            var balance = await _context.LeaveBalances
                .FirstOrDefaultAsync(lb => lb.EmployeeId == request.EmployeeId 
                    && lb.LeaveTypeId == request.Request.LeaveTypeId 
                    && lb.Year == DateTime.Now.Year, cancellationToken);

            if (balance == null || balance.AvailableDays < daysRequested)
                return Result<int>.Failure("Insufficient leave balance.");
        }

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = request.EmployeeId,
            LeaveTypeId = request.Request.LeaveTypeId,
            StartDate = request.Request.StartDate,
            EndDate = request.Request.EndDate,
            DaysRequested = daysRequested,
            Reason = request.Request.Reason,
            Status = LeaveStatus.Pending,
            IsHalfDay = request.Request.IsHalfDay,
            HalfDayPeriod = request.Request.HalfDayPeriod,
            SubmittedDate = DateTime.UtcNow
        };

        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(leaveRequest.Id);
    }

    private static decimal CalculateWorkingDays(DateTime startDate, DateTime endDate)
    {
        var workingDays = 0m;
        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
                workingDays++;
            
            currentDate = currentDate.AddDays(1);
        }

        return workingDays;
    }
}

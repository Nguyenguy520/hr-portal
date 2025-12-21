using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Leave.Commands;

public class ApproveLeaveRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
    public string? Comments { get; set; }
}

public class RejectLeaveRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
    public string RejectionComment { get; set; } = string.Empty;
}

public class CancelLeaveRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
}

public class SubmitLeaveRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
}

public class UpdateLeaveRequestCommand : IRequest<Result>
{
    public int Id { get; set; }
    public UpdateLeaveRequestRequest Request { get; set; } = null!;
}

public class UpdateLeaveRequestRequest
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsHalfDay { get; set; }
    public string? HalfDayPeriod { get; set; }
}

public class BulkApproveLeaveRequestsCommand : IRequest<Result<BulkApproveResult>>
{
    public List<int> RequestIds { get; set; } = new();
    public string? Comments { get; set; }
}

public class BulkApproveResult
{
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class RecalculateLeaveBalanceCommand : IRequest<Result>
{
    public int EmployeeId { get; set; }
}

public class ApproveLeaveRequestCommandHandler : IRequestHandler<ApproveLeaveRequestCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public ApproveLeaveRequestCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _context.LeaveRequests
            .Include(lr => lr.LeaveType)
            .FirstOrDefaultAsync(lr => lr.Id == request.Id, cancellationToken);

        if (leaveRequest == null)
            return Result.Failure("Leave request not found.");

        if (leaveRequest.Status != LeaveStatus.Pending)
            return Result.Failure("Only pending leave requests can be approved.");

        // Check leave balance
        var balance = await _context.LeaveBalances
            .FirstOrDefaultAsync(lb => lb.EmployeeId == leaveRequest.EmployeeId 
                && lb.LeaveTypeId == leaveRequest.LeaveTypeId 
                && lb.Year == DateTime.Now.Year, cancellationToken);

        if (balance != null && balance.AvailableDays < leaveRequest.DaysRequested)
            return Result.Failure("Insufficient leave balance.");

        // Approve the request
        leaveRequest.Status = LeaveStatus.Approved;
        leaveRequest.ApprovedDate = DateTime.UtcNow;
        leaveRequest.ApprovedBy = "Current User"; // TODO: Get from current user context

        // Deduct from balance
        if (balance != null)
        {
            balance.AvailableDays -= leaveRequest.DaysRequested;
            balance.UsedDays += leaveRequest.DaysRequested;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

public class RejectLeaveRequestCommandHandler : IRequestHandler<RejectLeaveRequestCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public RejectLeaveRequestCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(RejectLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _context.LeaveRequests
            .FirstOrDefaultAsync(lr => lr.Id == request.Id, cancellationToken);

        if (leaveRequest == null)
            return Result.Failure("Leave request not found.");

        if (leaveRequest.Status != LeaveStatus.Pending)
            return Result.Failure("Only pending leave requests can be rejected.");

        leaveRequest.Status = LeaveStatus.Rejected;
        leaveRequest.RejectionComment = request.RejectionComment;
        leaveRequest.ApprovedDate = DateTime.UtcNow;
        leaveRequest.ApprovedBy = "Current User"; // TODO: Get from current user context

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

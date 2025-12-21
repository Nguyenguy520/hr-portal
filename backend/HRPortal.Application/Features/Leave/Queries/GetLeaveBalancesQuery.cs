using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Leave;

namespace HRPortal.Application.Features.Leave.Queries;

public class GetLeaveBalancesQuery : IRequest<Result<List<LeaveBalanceDto>>>
{
    public int? EmployeeId { get; set; }
}

public class GetLeaveTypesQuery : IRequest<Result<List<LeaveTypeDto>>>
{
}

public class GetLeaveRequestByIdQuery : IRequest<Result<LeaveRequestDto>>
{
    public int Id { get; set; }
}

public class ExportLeaveRequestsQuery : IRequest<Result<ExportResult>>
{
    public int? EmployeeId { get; set; }
    public string? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class ExportResult
{
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public string FileName { get; set; } = string.Empty;
}

public class GetLeaveRequestByIdQueryHandler
    : IRequestHandler<GetLeaveRequestByIdQuery, Result<LeaveRequestDto>>
{
    private readonly IHRPortalDbContext _context;

    public GetLeaveRequestByIdQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<LeaveRequestDto>> Handle(GetLeaveRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var lr = await _context.LeaveRequests
            .Include(x => x.Employee)
            .Include(x => x.LeaveType)
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (lr is null)
            return Result<LeaveRequestDto>.Failure("Leave request not found.");

        var dto = new LeaveRequestDto
        {
            Id = lr.Id,
            EmployeeId = lr.EmployeeId,
            EmployeeName = lr.Employee.FullName,
            LeaveTypeId = lr.LeaveTypeId,
            LeaveTypeName = lr.LeaveType.Name,
            StartDate = lr.StartDate,
            EndDate = lr.EndDate,
            DaysRequested = lr.DaysRequested,
            Reason = lr.Reason,
            Status = lr.Status,
            RejectionComment = lr.RejectionComment,
            ApprovedDate = lr.ApprovedDate,
            ApprovedBy = lr.ApprovedBy,
            SubmittedDate = lr.SubmittedDate,
            IsHalfDay = lr.IsHalfDay,
            HalfDayPeriod = lr.HalfDayPeriod,
            CreatedAt = lr.CreatedAt
        };

        return Result<LeaveRequestDto>.Success(dto);
    }
}

public class GetLeaveBalancesQueryHandler : IRequestHandler<GetLeaveBalancesQuery, Result<List<LeaveBalanceDto>>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public GetLeaveBalancesQueryHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<LeaveBalanceDto>>> Handle(GetLeaveBalancesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.LeaveBalances
            .Include(lb => lb.Employee)
            .Include(lb => lb.LeaveType)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(lb => lb.EmployeeId == request.EmployeeId.Value);

        var balances = await query
            .Where(lb => lb.Year == DateTime.Now.Year)
            .ToListAsync(cancellationToken);

        var balanceDtos = _mapper.Map<List<LeaveBalanceDto>>(balances);
        return Result<List<LeaveBalanceDto>>.Success(balanceDtos);
    }
}

public class GetLeaveTypesQueryHandler : IRequestHandler<GetLeaveTypesQuery, Result<List<LeaveTypeDto>>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public GetLeaveTypesQueryHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<LeaveTypeDto>>> Handle(GetLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        var leaveTypes = await _context.LeaveTypes
            .Where(lt => lt.IsActive)
            .OrderBy(lt => lt.Name)
            .ToListAsync(cancellationToken);

        var leaveTypeDtos = _mapper.Map<List<LeaveTypeDto>>(leaveTypes);
        return Result<List<LeaveTypeDto>>.Success(leaveTypeDtos);
    }
}

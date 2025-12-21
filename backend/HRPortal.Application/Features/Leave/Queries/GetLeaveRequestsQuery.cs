using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Leave;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Leave.Queries;

public class GetLeaveRequestsQuery : IRequest<Result<List<LeaveRequestDto>>>
{
    public int? EmployeeId { get; set; }
    public LeaveStatus? Status { get; set; }
    public int? LeaveTypeId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetLeaveRequestsQueryHandler : IRequestHandler<GetLeaveRequestsQuery, Result<List<LeaveRequestDto>>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public GetLeaveRequestsQueryHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<LeaveRequestDto>>> Handle(GetLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.LeaveRequests
            .Include(lr => lr.Employee)
            .Include(lr => lr.LeaveType)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(lr => lr.EmployeeId == request.EmployeeId.Value);

        if (request.Status.HasValue)
            query = query.Where(lr => lr.Status == request.Status.Value);

        if (request.LeaveTypeId.HasValue)
            query = query.Where(lr => lr.LeaveTypeId == request.LeaveTypeId.Value);

        if (request.FromDate.HasValue)
            query = query.Where(lr => lr.StartDate >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(lr => lr.EndDate <= request.ToDate.Value);

        var leaveRequests = await query
            .OrderByDescending(lr => lr.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var leaveRequestDtos = leaveRequests.Select(lr => new LeaveRequestDto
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
        }).ToList();

        return Result<List<LeaveRequestDto>>.Success(leaveRequestDtos);
    }
}

using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Timesheets;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Timesheets.Queries;

public record GetTimesheetsQuery(
    int? EmployeeId = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    string? Status = null
) : IRequest<Result<List<TimesheetDto>>>;

public class GetTimesheetsQueryHandler : IRequestHandler<GetTimesheetsQuery, Result<List<TimesheetDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetTimesheetsQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<TimesheetDto>>> Handle(GetTimesheetsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Timesheets
            .Include(t => t.Employee)
            .Include(t => t.Entries)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(t => t.EmployeeId == request.EmployeeId.Value);

        if (request.FromDate.HasValue)
            query = query.Where(t => t.WeekStartDate >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(t => t.WeekEndDate <= request.ToDate.Value);

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<TimesheetStatus>(request.Status, true, out var status))
            query = query.Where(t => t.Status == status);

        var items = await query
            .OrderByDescending(t => t.WeekStartDate)
            .Select(t => new TimesheetDto
            {
                Id = t.Id,
                EmployeeId = t.EmployeeId,
                EmployeeName = t.Employee.FullName,
                WeekStartDate = t.WeekStartDate,
                WeekEndDate = t.WeekEndDate,
                Status = t.Status,
                TotalHours = t.TotalHours,
                SubmittedDate = t.SubmittedDate,
                ApprovedDate = t.ApprovedDate,
                ApprovedBy = t.ApprovedBy,
                RejectionComment = t.RejectionComment,
                IsLocked = t.IsLocked,
                Entries = t.Entries.Select(e => new TimesheetEntryDto
                {
                    Id = e.Id,
                    TimesheetId = e.TimesheetId,
                    Date = e.Date,
                    ProjectName = e.ProjectName,
                    TaskDescription = e.TaskDescription,
                    Hours = e.Hours,
                    IsBillable = e.IsBillable,
                    Notes = e.Notes
                }).ToList()
            })
            .ToListAsync(cancellationToken);

        return Result<List<TimesheetDto>>.Success(items);
    }
}

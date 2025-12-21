using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Timesheets;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.Application.Features.Timesheets.Queries;

public record GetTimesheetByIdQuery(int Id) : IRequest<Result<TimesheetDto>>;

public class GetTimesheetByIdQueryHandler : IRequestHandler<GetTimesheetByIdQuery, Result<TimesheetDto>>
{
    private readonly IHRPortalDbContext _context;

    public GetTimesheetByIdQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TimesheetDto>> Handle(GetTimesheetByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.Timesheets
            .Include(t => t.Employee)
            .Include(t => t.Entries)
            .Where(t => t.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (item == null)
            return Result<TimesheetDto>.Failure("Timesheet not found.");

        return Result<TimesheetDto>.Success(item);
    }
}

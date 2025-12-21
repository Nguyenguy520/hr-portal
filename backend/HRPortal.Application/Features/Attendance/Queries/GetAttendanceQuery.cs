using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Attendance;

namespace HRPortal.Application.Features.Attendance.Queries;

public record GetAttendanceQuery(
    int? EmployeeId = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<List<AttendanceDto>>>;

public record GetAttendanceSummaryQuery(
    int EmployeeId,
    DateTime FromDate,
    DateTime ToDate
) : IRequest<Result<AttendanceSummaryDto>>;

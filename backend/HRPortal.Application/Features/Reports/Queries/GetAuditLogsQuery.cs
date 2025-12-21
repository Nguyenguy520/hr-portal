using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Reports;

namespace HRPortal.Application.Features.Reports.Queries;

public record GetAuditLogsQuery(
    string? UserId = null,
    string? EntityName = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    int PageNumber = 1,
    int PageSize = 50
) : IRequest<Result<List<AuditLogDto>>>;

public record GetAttendanceReportQuery(
    int? EmployeeId = null,
    int? DepartmentId = null,
    DateTime FromDate = default,
    DateTime ToDate = default
) : IRequest<Result<AttendanceReportDto>>;


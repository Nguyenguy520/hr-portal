using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Reports;

namespace HRPortal.Application.Features.Reports.Queries;

public record GetPerformanceReportQuery(
    int? EmployeeId = null,
    int? DepartmentId = null,
    int? ReviewCycleId = null
) : IRequest<Result<PerformanceReportDto>>;

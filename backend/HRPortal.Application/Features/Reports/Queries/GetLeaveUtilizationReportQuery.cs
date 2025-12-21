using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Reports;

namespace HRPortal.Application.Features.Reports.Queries;

public record GetLeaveUtilizationReportQuery(
    int? DepartmentId = null,
    int? Year = null
) : IRequest<Result<LeaveUtilizationReportDto>>;

public record GetPayrollSummaryReportQuery(
    int PayRunId
) : IRequest<Result<PayrollSummaryReportDto>>;


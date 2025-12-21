using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Reports.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("dashboard")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetDashboardReport()
    {
        var result = await _mediator.Send(new GetDashboardReportQuery());
        return Ok(result);
    }

    [HttpGet("headcount")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetHeadcountReport([FromQuery] GetHeadcountReportQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("attendance")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAttendanceReport([FromQuery] GetAttendanceReportQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("leave-utilization")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetLeaveUtilizationReport([FromQuery] GetLeaveUtilizationReportQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("payroll-summary")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> GetPayrollSummaryReport([FromQuery] GetPayrollSummaryReportQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("performance")]
    [Authorize(Policy = "PerformanceReview")]
    public async Task<IActionResult> GetPerformanceReport([FromQuery] GetPerformanceReportQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("audit-logs")]
    [Authorize(Roles = "SuperAdmin,HR")]
    public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

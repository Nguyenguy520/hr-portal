using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Payroll.Commands;
using HRPortal.Application.Features.Payroll.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PayrollController : ControllerBase
{
    private readonly IMediator _mediator;

    public PayrollController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Payroll Calendars
    [HttpGet("calendars")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> GetPayrollCalendars()
    {
        var result = await _mediator.Send(new GetPayrollCalendarsQuery());
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpPost("calendars")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> CreatePayrollCalendar([FromBody] CreatePayrollCalendarCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return CreatedAtAction(nameof(GetPayrollCalendars), new { id = result.Data }, result.Data);
    }

    // Pay Runs
    [HttpGet("runs")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> GetPayRuns([FromQuery] GetPayRunsQuery query)
    {
        var result = await _mediator.Send(query);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpGet("runs/{id}")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> GetPayRun(int id)
    {
        var result = await _mediator.Send(new GetPayRunByIdQuery(id));
        if (!result.Succeeded) return NotFound(result.Errors);
        return Ok(result.Data);
    }

    [HttpPost("runs")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> CreatePayRun([FromBody] CreatePayRunCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return CreatedAtAction(nameof(GetPayRun), new { id = result.Data }, result.Data);
    }

    [HttpPut("runs/{id}/process")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> ProcessPayRun(int id)
    {
        var result = await _mediator.Send(new ProcessPayRunCommand(id));
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    [HttpPut("runs/{id}/approve")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> ApprovePayRun(int id)
    {
        var result = await _mediator.Send(new ApprovePayRunCommand(id));
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    // Payslips
    [HttpGet("payslips")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetPayslips([FromQuery] GetPayslipsQuery query)
    {
        var result = await _mediator.Send(query);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpGet("payslips/{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetPayslip(int id)
    {
        var result = await _mediator.Send(new GetPayslipByIdQuery(id));
        if (!result.Succeeded) return NotFound(result.Errors);
        return Ok(result.Data);
    }

    [HttpGet("payslips/{id}/pdf")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> DownloadPayslipPdf(int id)
    {
        var result = await _mediator.Send(new GeneratePayslipPdfCommand(id));
        if (!result.Succeeded || result.Data == null) return BadRequest(result.Errors);
        return File(result.Data, "application/pdf", $"payslip-{id}.pdf");
    }

    [HttpPost("payslips/email")]
    [Authorize(Policy = "PayrollRun")]
    public async Task<IActionResult> EmailPayslips([FromBody] EmailPayslipsCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}


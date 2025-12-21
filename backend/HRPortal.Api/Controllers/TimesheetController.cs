using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Timesheets.Commands;
using HRPortal.Application.Features.Timesheets.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TimesheetController : ControllerBase
{
    private readonly IMediator _mediator;

    public TimesheetController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetTimesheets([FromQuery] GetTimesheetsQuery query)
    {
        var result = await _mediator.Send(query);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetTimesheet(int id)
    {
        var result = await _mediator.Send(new GetTimesheetByIdQuery(id));
        if (!result.Succeeded) return NotFound(result.Errors);
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateTimesheet([FromBody] CreateTimesheetCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return CreatedAtAction(nameof(GetTimesheet), new { id = result.Data }, result.Data);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UpdateTimesheet(int id, [FromBody] UpdateTimesheetCommand command)
    {
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    [HttpPut("{id}/submit")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> SubmitTimesheet(int id)
    {
        var result = await _mediator.Send(new SubmitTimesheetCommand(id));
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    [HttpPut("{id}/approve")]
    [Authorize(Policy = "LeavesApprove")]
    public async Task<IActionResult> ApproveTimesheet(int id)
    {
        var result = await _mediator.Send(new ApproveTimesheetCommand(id));
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    [HttpPut("{id}/reject")]
    [Authorize(Policy = "LeavesApprove")]
    public async Task<IActionResult> RejectTimesheet(int id, [FromBody] RejectTimesheetCommand command)
    {
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}


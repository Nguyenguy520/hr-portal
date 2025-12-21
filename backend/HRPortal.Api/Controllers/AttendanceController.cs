using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Attendance.Commands;
using HRPortal.Application.Features.Attendance.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public AttendanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAttendance([FromQuery] GetAttendanceQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAttendanceById(int id)
    {
        var result = await _mediator.Send(new GetAttendanceByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UpdateAttendance(int id, [FromBody] UpdateAttendanceCommand command)
    {
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }

    [HttpPost("bulk-import")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> BulkImportAttendance([FromForm] IFormFile file)
    {
        var result = await _mediator.Send(new BulkImportAttendanceCommand(file));
        return Ok(result);
    }

    [HttpGet("summary")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAttendanceSummary([FromQuery] GetAttendanceSummaryQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

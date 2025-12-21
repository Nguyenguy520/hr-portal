using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Organization.Commands;
using HRPortal.Application.Features.Organization.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrganizationController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrganizationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Departments
    [HttpGet("departments")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetDepartments()
    {
        var result = await _mediator.Send(new GetDepartmentsQuery());
        return Ok(result);
    }

    [HttpGet("departments/{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetDepartment(int id)
    {
        var result = await _mediator.Send(new GetDepartmentByIdQuery(id));
        return Ok(result);
    }

    [HttpPost("departments")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetDepartment), new { id = result.Data }, result);
    }

    [HttpPut("departments/{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentCommand command)
    {
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }

    [HttpDelete("departments/{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var result = await _mediator.Send(new DeleteDepartmentCommand(id));
        return Ok(result);
    }

    // Job Titles
    [HttpGet("job-titles")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetJobTitles()
    {
        var result = await _mediator.Send(new GetJobTitlesQuery());
        return Ok(result);
    }

    [HttpPost("job-titles")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateJobTitle([FromBody] CreateJobTitleCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // Locations
    [HttpGet("locations")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetLocations()
    {
        var result = await _mediator.Send(new GetLocationsQuery());
        return Ok(result);
    }

    [HttpPost("locations")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateLocation([FromBody] CreateLocationCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // Shifts
    [HttpGet("shifts")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetShifts()
    {
        var result = await _mediator.Send(new GetShiftsQuery());
        return Ok(result);
    }

    [HttpPost("shifts")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateShift([FromBody] CreateShiftCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // Holidays
    [HttpGet("holidays")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetHolidays()
    {
        var result = await _mediator.Send(new GetHolidaysQuery());
        return Ok(result);
    }

    [HttpPost("holidays")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateHoliday([FromBody] CreateHolidayCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}

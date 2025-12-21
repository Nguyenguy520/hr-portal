using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Employees.Commands;
using HRPortal.Application.Features.Employees.Queries;
using HRPortal.Application.DTOs.Employees;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all employees with filtering and pagination
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetEmployees([FromQuery] GetEmployeesQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(result.Data);
    }

    /// <summary>
    /// Get employee by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var query = new GetEmployeeByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return NotFound(result.Errors);

        return Ok(result.Data);
    }

    /// <summary>
    /// Create new employee
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
    {
        var command = new CreateEmployeeCommand { Employee = request };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return CreatedAtAction(nameof(GetEmployee), new { id = result.Data }, result.Data);
    }

    /// <summary>
    /// Update employee
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeRequest request)
    {
        if (id != request.Id)
            return BadRequest("ID mismatch");

        var command = new UpdateEmployeeCommand { Employee = request };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return NoContent();
    }

    /// <summary>
    /// Delete employee (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var command = new DeleteEmployeeCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return NoContent();
    }

    /// <summary>
    /// Upload employee profile picture
    /// </summary>
    [HttpPost("{id}/profile-picture")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UploadProfilePicture(int id, IFormFile file)
    {
        var command = new UploadProfilePictureCommand(id, file);
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { profilePictureUrl = result.Data });
    }

    /// <summary>
    /// Bulk import employees from CSV
    /// </summary>
    [HttpPost("bulk-import")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> BulkImportEmployees(IFormFile file)
    {
        var command = new BulkImportEmployeesCommand(file);
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(result.Data);
    }
}

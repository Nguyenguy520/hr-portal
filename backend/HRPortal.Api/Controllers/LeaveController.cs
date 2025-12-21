using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Leave.Commands;
using HRPortal.Application.Features.Leave.Queries;
using HRPortal.Application.DTOs.Leave;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get leave requests with filtering
    /// </summary>
    [HttpGet("requests")]
    public async Task<IActionResult> GetLeaveRequests([FromQuery] GetLeaveRequestsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(result.Data);
    }

    /// <summary>
    /// Get leave request by ID
    /// </summary>
    [HttpGet("requests/{id}")]
    public async Task<IActionResult> GetLeaveRequest(int id)
    {
        var query = new GetLeaveRequestByIdQuery { Id = id };
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return NotFound(result.Errors);

        return Ok(result.Data);
    }

    /// <summary>
    /// Create new leave request
    /// </summary>
    [HttpPost("requests")]
    public async Task<IActionResult> CreateLeaveRequest([FromBody] CreateLeaveRequestRequest request)
    {
        var userId = User.FindFirst("sub")?.Value ?? User.FindFirst("id")?.Value;
        var command = new CreateLeaveRequestCommand 
        { 
            EmployeeId = GetEmployeeIdFromUserId(userId), 
            Request = request 
        };
        
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return CreatedAtAction(nameof(GetLeaveRequest), new { id = result.Data }, result.Data);
    }

    /// <summary>
    /// Update leave request
    /// </summary>
    [HttpPut("requests/{id}")]
    public async Task<IActionResult> UpdateLeaveRequest(int id, [FromBody] UpdateLeaveRequestRequest request)
    {
        var command = new UpdateLeaveRequestCommand { Id = id, Request = request };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return NoContent();
    }

    /// <summary>
    /// Submit leave request for approval
    /// </summary>
    [HttpPost("requests/{id}/submit")]
    public async Task<IActionResult> SubmitLeaveRequest(int id)
    {
        var command = new SubmitLeaveRequestCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "Leave request submitted successfully" });
    }

    /// <summary>
    /// Approve leave request (Manager/HR only)
    /// </summary>
    [HttpPost("requests/{id}/approve")]
    [Authorize(Policy = "LeavesApprove")]
    public async Task<IActionResult> ApproveLeaveRequest(int id, [FromBody] ApproveLeaveRequest request)
    {
        var command = new ApproveLeaveRequestCommand { Id = id, Comments = request.Comments };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "Leave request approved successfully" });
    }

    /// <summary>
    /// Reject leave request (Manager/HR only)
    /// </summary>
    [HttpPost("requests/{id}/reject")]
    [Authorize(Policy = "LeavesApprove")]
    public async Task<IActionResult> RejectLeaveRequest(int id, [FromBody] RejectLeaveRequest request)
    {
        var command = new RejectLeaveRequestCommand { Id = id, RejectionComment = request.RejectionComment };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "Leave request rejected successfully" });
    }

    /// <summary>
    /// Cancel leave request
    /// </summary>
    [HttpPost("requests/{id}/cancel")]
    public async Task<IActionResult> CancelLeaveRequest(int id)
    {
        var command = new CancelLeaveRequestCommand { Id = id };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "Leave request cancelled successfully" });
    }

    /// <summary>
    /// Bulk approve leave requests
    /// </summary>
    [HttpPost("requests/bulk-approve")]
    [Authorize(Policy = "LeavesApprove")]
    public async Task<IActionResult> BulkApproveLeaveRequests([FromBody] BulkApproveLeaveRequestsCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(result.Data);
    }

    /// <summary>
    /// Get leave balances
    /// </summary>
    [HttpGet("balances")]
    public async Task<IActionResult> GetLeaveBalances([FromQuery] GetLeaveBalancesQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(result.Data);
    }

    /// <summary>
    /// Recalculate leave balance for employee
    /// </summary>
    [HttpPost("balances/recalculate/{employeeId}")]
    [Authorize(Roles = "HR,SuperAdmin")]
    public async Task<IActionResult> RecalculateLeaveBalance(int employeeId)
    {
        var command = new RecalculateLeaveBalanceCommand { EmployeeId = employeeId };
        var result = await _mediator.Send(command);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "Leave balance recalculated successfully" });
    }

    /// <summary>
    /// Export leave requests to CSV
    /// </summary>
    [HttpGet("requests/export/csv")]
    public async Task<IActionResult> ExportLeaveRequestsToCsv([FromQuery] ExportLeaveRequestsQuery query)
    {
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return File(result.Data!.FileContent, "text/csv", result.Data.FileName);
    }

    /// <summary>
    /// Get leave types
    /// </summary>
    [HttpGet("types")]
    public async Task<IActionResult> GetLeaveTypes()
    {
        var query = new GetLeaveTypesQuery();
        var result = await _mediator.Send(query);
        
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(result.Data);
    }

    private int GetEmployeeIdFromUserId(string? userId)
    {
        // This would typically be resolved from the database
        // For now, returning a placeholder
        return 1;
    }
}

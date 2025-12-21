using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Performance.Commands;
using HRPortal.Application.Features.Performance.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PerformanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public PerformanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Review Cycles
    [HttpGet("cycles")]
    [Authorize(Policy = "PerformanceReview")]
    public async Task<IActionResult> GetReviewCycles()
    {
        var result = await _mediator.Send(new GetReviewCyclesQuery());
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpPost("cycles")]
    [Authorize(Policy = "PerformanceReview")]
    public async Task<IActionResult> CreateReviewCycle([FromBody] CreateReviewCycleCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return CreatedAtAction(nameof(GetReviewCycles), new { id = result.Data }, result.Data);
    }

    // Goals
    [HttpGet("goals")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetGoals([FromQuery] GetGoalsQuery query)
    {
        var result = await _mediator.Send(query);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpPost("goals")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateGoal([FromBody] CreateGoalCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return CreatedAtAction(nameof(GetGoals), new { id = result.Data }, result.Data);
    }

    [HttpPut("goals/{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UpdateGoal(int id, [FromBody] UpdateGoalCommand command)
    {
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }

    // Performance Reviews
    [HttpGet("reviews")]
    [Authorize(Policy = "PerformanceReview")]
    public async Task<IActionResult> GetPerformanceReviews([FromQuery] GetPerformanceReviewsQuery query)
    {
        var result = await _mediator.Send(query);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(result.Data);
    }

    [HttpPost("reviews")]
    [Authorize(Policy = "PerformanceReview")]
    public async Task<IActionResult> CreatePerformanceReview([FromBody] CreatePerformanceReviewCommand command)
    {
        var result = await _mediator.Send(command);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return CreatedAtAction(nameof(GetPerformanceReviews), new { id = result.Data }, result.Data);
    }

    [HttpPut("reviews/{id}/submit")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> SubmitPerformanceReview(int id, [FromBody] SubmitPerformanceReviewCommand command)
    {
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return NoContent();
    }
}


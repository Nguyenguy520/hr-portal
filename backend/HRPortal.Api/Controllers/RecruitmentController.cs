using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Recruitment.Commands;
using HRPortal.Application.Features.Recruitment.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecruitmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecruitmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Job Postings
    [HttpGet("jobs")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> GetJobPostings([FromQuery] GetJobPostingsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("jobs/{id}")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> GetJobPosting(int id)
    {
        // CS7036 fix: call the record constructor
        var result = await _mediator.Send(new GetJobPostingByIdQuery(id));
        return Ok(result);
    }

    [HttpPost("jobs")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> CreateJobPosting([FromBody] CreateJobPostingCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("jobs/{id}")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> UpdateJobPosting(int id, [FromBody] UpdateJobPostingCommand command)
    {
        // CS8852 fix: use 'with' to set init-only Id
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }

    // Applicants
    [HttpGet("applicants")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> GetApplicants([FromQuery] GetApplicantsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("applicants/{id}")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> GetApplicant(int id)
    {
        // CS7036 fix: call the record constructor
        var result = await _mediator.Send(new GetApplicantByIdQuery(id));
        return Ok(result);
    }

    [HttpPost("applicants")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateApplicant([FromBody] CreateApplicantCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("applicants/{id}/status")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> UpdateApplicantStatus(int id, [FromBody] UpdateApplicantStatusCommand command)
    {
        // CS8852 fix: use 'with' to set init-only Id
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }

    // Interviews
    [HttpGet("interviews")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> GetInterviews([FromQuery] GetInterviewsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("interviews")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> ScheduleInterview([FromBody] ScheduleInterviewCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("interviews/{id}")]
    [Authorize(Policy = "RecruitmentManage")]
    public async Task<IActionResult> UpdateInterview(int id, [FromBody] UpdateInterviewCommand command)
    {
        // CS8852 fix: use 'with' to set init-only Id
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Announcements.Commands;
using HRPortal.Application.Features.Announcements.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnnouncementsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AnnouncementsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAnnouncements([FromQuery] GetAnnouncementsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAnnouncement(int id)
    {
        // Use record constructor (fixes CS7036)
        var result = await _mediator.Send(new GetAnnouncementByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateAnnouncement([FromBody] CreateAnnouncementCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UpdateAnnouncement(int id, [FromBody] UpdateAnnouncementCommand command)
    {
        // Inject route id immutably (fixes CS8852)
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> DeleteAnnouncement(int id)
    {
        // Use record constructor (fixes CS7036)
        var result = await _mediator.Send(new DeleteAnnouncementCommand(id));
        return Ok(result);
    }

    [HttpPut("{id}/pin")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> PinAnnouncement(int id)
    {
        var result = await _mediator.Send(new PinAnnouncementCommand(id));
        return Ok(result);
    }

    // Optional:
    [HttpPut("{id}/unpin")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UnpinAnnouncement(int id)
    {
        var result = await _mediator.Send(new UnpinAnnouncementCommand(id));
        return Ok(result);
    }
}

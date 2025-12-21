using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using HRPortal.Application.Features.Documents.Commands;
using HRPortal.Application.Features.Documents.Queries;

namespace HRPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocumentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetDocuments([FromQuery] GetDocumentsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetDocument(int id)
    {
        // Use the record constructor instead of object initializer
        var result = await _mediator.Send(new GetDocumentByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("{id}/download")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        // Use the record constructor
        var result = await _mediator.Send(new DownloadDocumentCommand(id));
        if (result.Succeeded && result.Data != null)
        {
            return File(result.Data.Content, result.Data.ContentType, result.Data.FileName);
        }
        return BadRequest(result.Errors);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> DeleteDocument(int id)
    {
        // Use the record constructor
        var result = await _mediator.Send(new DeleteDocumentCommand(id));
        return Ok(result);
    }

    // Assets
    [HttpGet("assets")]
    [Authorize(Policy = "EmployeesRead")]
    public async Task<IActionResult> GetAssets([FromQuery] GetAssetsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("assets")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> CreateAsset([FromBody] CreateAssetCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("assets/{id}/assign")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> AssignAsset(int id, [FromBody] AssignAssetCommand command)
    {
        // If the command is a record with init-only Id, inject route id via 'with'
        // NOTE: property name is assumed to be 'Id' (error showed no 'AssetId' member)
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }

    [HttpPut("assets/{id}/return")]
    [Authorize(Policy = "EmployeesWrite")]
    public async Task<IActionResult> ReturnAsset(int id, [FromBody] ReturnAssetCommand command)
    {
        // Accept the rest of the payload from body; inject route id immutably
        var finalCommand = command with { Id = id };
        var result = await _mediator.Send(finalCommand);
        return Ok(result);
    }
}

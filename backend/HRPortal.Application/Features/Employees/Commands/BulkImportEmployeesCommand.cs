using MediatR;
using HRPortal.Application.Common.Models;
using Microsoft.AspNetCore.Http;

namespace HRPortal.Application.Features.Employees.Commands;

public record BulkImportEmployeesCommand(IFormFile File) : IRequest<Result<BulkImportResultDto>>;

public class BulkImportResultDto
{
    public int TotalRecords { get; set; }
    public int SuccessfulImports { get; set; }
    public int FailedImports { get; set; }
    public List<string> Errors { get; set; } = [];
}

using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Documents.Commands;

public record DownloadDocumentCommand(int Id) : IRequest<Result<DocumentDownloadDto>>;

public class DocumentDownloadDto
{
    public byte[] Content { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}

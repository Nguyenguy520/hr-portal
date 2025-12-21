using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Documents.Commands;

public record CreateDocumentCommand(
    int EmployeeId,
    string Name,
    string? Description,
    string DocumentType,
    string FilePath,
    string FileName,
    string ContentType,
    long FileSize,
    DateTime? ExpiryDate,
    bool IsConfidential
) : IRequest<Result<int>>;


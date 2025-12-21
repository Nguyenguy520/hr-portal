using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Documents;

namespace HRPortal.Application.Features.Documents.Queries;

public record GetDocumentByIdQuery(int Id) : IRequest<Result<DocumentDto>>;

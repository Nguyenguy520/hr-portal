using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Documents.Commands;

public record DeleteDocumentCommand(int Id) : IRequest<Result>;

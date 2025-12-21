using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Documents;

namespace HRPortal.Application.Features.Documents.Queries;

public record GetDocumentsQuery(
    int? EmployeeId = null,
    string? DocumentType = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<List<DocumentDto>>>;

public record GetAssetsQuery(
    int? EmployeeId = null,
    string? AssetType = null,
    bool? IsActive = null
) : IRequest<Result<List<AssetDto>>>;

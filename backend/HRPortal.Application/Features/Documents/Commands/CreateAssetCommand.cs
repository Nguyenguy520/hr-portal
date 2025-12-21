using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Documents.Commands;

public record CreateAssetCommand(
    string AssetNumber,
    string Name,
    string? Description,
    string AssetType,
    string SerialNumber,
    string? Model,
    string? Brand,
    decimal? PurchasePrice,
    DateTime? PurchaseDate,
    DateTime? WarrantyExpiry
) : IRequest<Result<int>>;

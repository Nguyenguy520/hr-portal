using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Organization.Commands;

public record CreateLocationCommand(
    string Name,
    string Code,
    string Address,
    string City,
    string State,
    string PostalCode,
    string Country,
    string TimeZone
) : IRequest<Result<int>>;


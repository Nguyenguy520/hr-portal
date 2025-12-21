using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Organization;

namespace HRPortal.Application.Features.Organization.Queries;

public record GetLocationsQuery() : IRequest<Result<List<LocationDto>>>;

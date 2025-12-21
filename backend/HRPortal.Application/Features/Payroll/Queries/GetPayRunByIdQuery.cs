using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Payroll;

namespace HRPortal.Application.Features.Payroll.Queries;

public record GetPayRunByIdQuery(int Id) : IRequest<Result<PayRunDto>>;

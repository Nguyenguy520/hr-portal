using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Payroll.Commands;

public record CreatePayrollCalendarCommand(
    string Name,
    string PayFrequency,
    DateTime StartDate,
    DateTime EndDate
) : IRequest<Result<int>>;


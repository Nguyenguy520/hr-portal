using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Payroll.Commands;

public record CreatePayRunCommand(
    int PayrollCalendarId,
    DateTime PayPeriodStart,
    DateTime PayPeriodEnd,
    DateTime PayDate
) : IRequest<Result<int>>;

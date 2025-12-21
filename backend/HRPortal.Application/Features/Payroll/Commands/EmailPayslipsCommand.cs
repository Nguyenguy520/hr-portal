using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Payroll.Commands;

public record EmailPayslipsCommand(
    int PayRunId,
    List<int>? EmployeeIds = null
) : IRequest<Result>;

using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Payroll.Commands;

public record ProcessPayRunCommand(int Id) : IRequest<Result>;

public record GeneratePayslipCommand(int PayRunId, int EmployeeId) : IRequest<Result<int>>;

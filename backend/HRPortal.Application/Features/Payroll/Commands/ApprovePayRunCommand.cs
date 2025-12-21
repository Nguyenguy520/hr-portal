using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Payroll.Commands;

public record ApprovePayRunCommand(int Id) : IRequest<Result>;

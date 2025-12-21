using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Payroll.Commands;

public record GeneratePayslipPdfCommand(int Id) : IRequest<Result<byte[]>>;

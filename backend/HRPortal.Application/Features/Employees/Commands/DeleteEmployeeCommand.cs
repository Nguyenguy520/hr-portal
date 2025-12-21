using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Employees.Commands;

public class DeleteEmployeeCommand : IRequest<Result>
{
    public int Id { get; set; }
}

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand, Result>
{
    private readonly IHRPortalDbContext _context;

    public DeleteEmployeeCommandHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (employee == null)
            return Result.Failure("Employee not found.");

        // Soft delete
        employee.Status = EmploymentStatus.Terminated;
        employee.TerminationDate = DateTime.UtcNow;
        employee.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Employees;

namespace HRPortal.Application.Features.Employees.Commands;

public class UpdateEmployeeCommand : IRequest<Result>
{
    public UpdateEmployeeRequest Employee { get; set; } = null!;
}

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Employee.Id)
            .GreaterThan(0).WithMessage("Employee ID is required.");

        RuleFor(x => x.Employee.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.Employee.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.Employee.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
    }
}

public sealed class UpdateEmployeeCommandHandler
    : IRequestHandler<UpdateEmployeeCommand, Result>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public UpdateEmployeeCommandHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result> Handle(UpdateEmployeeCommand request, CancellationToken ct)
    {
        var dto = request.Employee;

        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == dto.Id, ct);

        if (employee is null)
            return Result.Failure("Employee not found.");

        // Email must be unique (excluding current)
        var emailTaken = await _context.Employees
            .AnyAsync(e => e.Email == dto.Email && e.Id != dto.Id, ct);

        if (emailTaken)
            return Result.Failure("Email already exists.");

        _mapper.Map(dto, employee);
        employee.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result.Success();
    }
}

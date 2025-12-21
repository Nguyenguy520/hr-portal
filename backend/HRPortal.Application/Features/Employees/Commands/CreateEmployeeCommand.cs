using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Employees;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Application.Features.Employees.Commands;

public class CreateEmployeeCommand : IRequest<Result<int>>
{
    public CreateEmployeeRequest Employee { get; set; } = null!;
}

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.Employee.EmployeeNumber)
            .NotEmpty().WithMessage("Employee number is required.")
            .MaximumLength(20).WithMessage("Employee number must not exceed 20 characters.");

        RuleFor(x => x.Employee.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.Employee.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.Employee.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.");

        RuleFor(x => x.Employee.HireDate)
            .NotEmpty().WithMessage("Hire date is required.")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("Hire date cannot be in the future.");

        RuleFor(x => x.Employee.BaseSalary)
            .GreaterThan(0).WithMessage("Base salary must be greater than 0.");

        RuleFor(x => x.Employee.DepartmentId)
            .GreaterThan(0).WithMessage("Department is required.");

        RuleFor(x => x.Employee.JobTitleId)
            .GreaterThan(0).WithMessage("Job title is required.");
    }
}

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result<int>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public CreateEmployeeCommandHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<int>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Check if employee number already exists
        var existingEmployee = await _context.Employees
            .FirstOrDefaultAsync(e => e.EmployeeNumber == request.Employee.EmployeeNumber, cancellationToken);
        
        if (existingEmployee != null)
            return Result<int>.Failure("Employee number already exists.");

        // Check if email already exists
        var existingEmail = await _context.Employees
            .FirstOrDefaultAsync(e => e.Email == request.Employee.Email, cancellationToken);
        
        if (existingEmail != null)
            return Result<int>.Failure("Email already exists.");

        // Validate department exists
        var departmentExists = await _context.Departments
            .AnyAsync(d => d.Id == request.Employee.DepartmentId && d.IsActive, cancellationToken);
        
        if (!departmentExists)
            return Result<int>.Failure("Invalid department.");

        // Validate job title exists
        var jobTitleExists = await _context.JobTitles
            .AnyAsync(jt => jt.Id == request.Employee.JobTitleId && jt.IsActive, cancellationToken);
        
        if (!jobTitleExists)
            return Result<int>.Failure("Invalid job title.");

        // Validate manager exists if provided
        if (request.Employee.ManagerId.HasValue)
        {
            var managerExists = await _context.Employees
                .AnyAsync(e => e.Id == request.Employee.ManagerId && e.Status == Domain.Enums.EmploymentStatus.Active, cancellationToken);
            
            if (!managerExists)
                return Result<int>.Failure("Invalid manager.");
        }

        var employee = _mapper.Map<Employee>(request.Employee);
        employee.Status = Domain.Enums.EmploymentStatus.Active;

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(employee.Id);
    }
}

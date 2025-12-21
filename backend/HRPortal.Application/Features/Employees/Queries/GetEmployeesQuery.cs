using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using HRPortal.Application.Common.Interfaces;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Employees;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Employees.Queries;

public class GetEmployeesQuery : IRequest<Result<List<EmployeeDto>>>
{
    public string? SearchTerm { get; set; }
    public int? DepartmentId { get; set; }
    public EmploymentStatus? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, Result<List<EmployeeDto>>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public GetEmployeesQueryHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<List<EmployeeDto>>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Employees
            .Include(e => e.Department)
            .Include(e => e.JobTitle)
            .Include(e => e.Manager)
            .Include(e => e.Location)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            query = query.Where(e => 
                e.FirstName.Contains(request.SearchTerm) ||
                e.LastName.Contains(request.SearchTerm) ||
                e.EmployeeNumber.Contains(request.SearchTerm) ||
                e.Email.Contains(request.SearchTerm));
        }

        if (request.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == request.DepartmentId.Value);

        if (request.Status.HasValue)
            query = query.Where(e => e.Status == request.Status.Value);

        var employees = await query
            .OrderBy(e => e.EmployeeNumber)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var employeeDtos = _mapper.Map<List<EmployeeDto>>(employees);
        return Result<List<EmployeeDto>>.Success(employeeDtos);
    }
}


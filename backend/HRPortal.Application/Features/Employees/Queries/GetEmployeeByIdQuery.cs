using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Employees;
using HRPortal.Application.Common.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.Application.Features.Employees.Queries;

public record GetEmployeeByIdQuery(int Id) : IRequest<Result<EmployeeDto>>;

public class GetEmployeeByIdQueryHandler
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>
{
    private readonly IHRPortalDbContext _context;
    private readonly IMapper _mapper;

    public GetEmployeeByIdQueryHandler(IHRPortalDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<EmployeeDto>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.JobTitle)
            .Include(e => e.Manager)
            .Include(e => e.Location)
            .Include(e => e.Shift)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (employee is null)
            return Result<EmployeeDto>.Failure("Employee not found.");

        var dto = _mapper.Map<EmployeeDto>(employee);
        return Result<EmployeeDto>.Success(dto);
    }
}

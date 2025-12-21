using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Payroll;
using HRPortal.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using HRPortal.Domain.Enums;

namespace HRPortal.Application.Features.Payroll.Queries;

public record GetPayrollCalendarsQuery() : IRequest<Result<List<PayrollCalendarDto>>>;

public record GetPayRunsQuery(
    int? PayrollCalendarId = null,
    int? Year = null
) : IRequest<Result<List<PayRunDto>>>;

public record GetPayslipsQuery(
    int? EmployeeId = null,
    int? PayRunId = null
) : IRequest<Result<List<PayslipDto>>>;

public class GetPayrollCalendarsQueryHandler : IRequestHandler<GetPayrollCalendarsQuery, Result<List<PayrollCalendarDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetPayrollCalendarsQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<PayrollCalendarDto>>> Handle(GetPayrollCalendarsQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.PayrollCalendars
            .OrderByDescending(pc => pc.CreatedAt)
            .Select(pc => new PayrollCalendarDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Description = pc.Description ?? string.Empty,
                PayFrequency = pc.Frequency,
                PayDay = pc.StartDate.Day,
                IsActive = pc.IsActive,
                CreatedAt = pc.CreatedAt
            })
            .ToListAsync(cancellationToken);
        return Result<List<PayrollCalendarDto>>.Success(items);
    }
}

public class GetPayRunsQueryHandler : IRequestHandler<GetPayRunsQuery, Result<List<PayRunDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetPayRunsQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<PayRunDto>>> Handle(GetPayRunsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.PayRuns
            .Include(pr => pr.PayrollCalendar)
            .AsQueryable();

        if (request.PayrollCalendarId.HasValue)
            query = query.Where(pr => pr.PayrollCalendarId == request.PayrollCalendarId.Value);

        if (request.Year.HasValue)
            query = query.Where(pr => pr.PayDate.Year == request.Year.Value);

        var items = await query
            .OrderByDescending(pr => pr.PayDate)
            .Select(pr => new PayRunDto
            {
                Id = pr.Id,
                PayRunNumber = pr.PayRunNumber,
                PayrollCalendarId = pr.PayrollCalendarId,
                PayrollCalendarName = pr.PayrollCalendar.Name,
                PayPeriodStart = pr.PayPeriodStart,
                PayPeriodEnd = pr.PayPeriodEnd,
                PayDate = pr.PayDate,
                Status = pr.Status,
                TotalGrossPay = pr.TotalGrossPay,
                TotalDeductions = pr.TotalDeductions,
                TotalNetPay = pr.TotalNetPay,
                EmployeeCount = pr.Payslips.Count,
                CreatedAt = pr.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<List<PayRunDto>>.Success(items);
    }
}

public class GetPayslipsQueryHandler : IRequestHandler<GetPayslipsQuery, Result<List<PayslipDto>>>
{
    private readonly IHRPortalDbContext _context;

    public GetPayslipsQueryHandler(IHRPortalDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<PayslipDto>>> Handle(GetPayslipsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Payslips
            .Include(ps => ps.Employee)
            .Include(ps => ps.PayRun)
            .AsQueryable();

        if (request.EmployeeId.HasValue)
            query = query.Where(ps => ps.EmployeeId == request.EmployeeId.Value);

        if (request.PayRunId.HasValue)
            query = query.Where(ps => ps.PayRunId == request.PayRunId.Value);

        var items = await query
            .OrderByDescending(ps => ps.PayDate)
            .Select(ps => new PayslipDto
            {
                Id = ps.Id,
                PayRunId = ps.PayRunId,
                PayRunNumber = ps.PayRun.PayRunNumber,
                EmployeeId = ps.EmployeeId,
                EmployeeName = ps.Employee.FullName,
                EmployeeNumber = ps.Employee.EmployeeNumber,
                BasicSalary = ps.BasicSalary,
                Allowances = (
                    ps.HouseRentAllowance +
                    ps.TransportAllowance +
                    ps.MedicalAllowance +
                    ps.OtherAllowances +
                    ps.LeaveEncashment +
                    ps.Bonus
                ),
                Overtime = ps.OvertimePay,
                GrossPay = ps.GrossPay,
                TaxDeduction = ps.IncomeTax,
                SocialSecurityDeduction = ps.ProvidentFund,
                OtherDeductions = ps.OtherDeductions,
                NetPay = ps.NetPay,
                Status = PayslipStatus.Generated,
                PayDate = ps.PayDate
            })
            .ToListAsync(cancellationToken);

        return Result<List<PayslipDto>>.Success(items);
    }
}

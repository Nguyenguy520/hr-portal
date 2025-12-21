using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Reports;

namespace HRPortal.Application.Features.Reports.Queries;

public record GetHolidaysReportQuery(int? Year = null) : IRequest<Result<List<HolidayReportDto>>>;


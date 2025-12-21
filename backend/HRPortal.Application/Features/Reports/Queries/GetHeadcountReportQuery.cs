using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Reports;

namespace HRPortal.Application.Features.Reports.Queries;

public record GetHeadcountReportQuery(
    int? DepartmentId = null,
    DateTime? AsOfDate = null
) : IRequest<Result<HeadcountReportDto>>;

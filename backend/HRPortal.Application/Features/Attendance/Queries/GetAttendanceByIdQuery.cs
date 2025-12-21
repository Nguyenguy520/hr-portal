using MediatR;
using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Attendance;

namespace HRPortal.Application.Features.Attendance.Queries;

public record GetAttendanceByIdQuery(int Id) : IRequest<Result<AttendanceDto>>;

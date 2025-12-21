using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Attendance.Commands;

public record CreateAttendanceCommand(
    int EmployeeId,
    DateTime Date,
    TimeSpan? CheckInTime,
    TimeSpan? CheckOutTime,
    string? Notes
) : IRequest<Result<int>>;

public record UpdateAttendanceCommand(
    int Id,
    TimeSpan? CheckInTime,
    TimeSpan? CheckOutTime,
    string? Notes
) : IRequest<Result>;

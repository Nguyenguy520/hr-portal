using MediatR;
using HRPortal.Application.Common.Models;

namespace HRPortal.Application.Features.Attendance.Commands;

public record MarkAttendanceCommand(
    int EmployeeId,
    DateTime Date,
    TimeSpan CheckInTime,
    string? Notes
) : IRequest<Result<int>>;

using MediatR;
using HRPortal.Application.Common.Models;
using Microsoft.AspNetCore.Http;

namespace HRPortal.Application.Features.Attendance.Commands;

public record BulkImportAttendanceCommand(IFormFile File) : IRequest<Result>;

using MediatR;
using HRPortal.Application.Common.Models;
using Microsoft.AspNetCore.Http;

namespace HRPortal.Application.Features.Employees.Commands;

public record UploadProfilePictureCommand(
    int EmployeeId,
    IFormFile File
) : IRequest<Result<string>>;

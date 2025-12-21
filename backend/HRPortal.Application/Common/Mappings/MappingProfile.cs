using AutoMapper;
using HRPortal.Application.DTOs.Auth;
using HRPortal.Application.DTOs.Employees;
using HRPortal.Application.DTOs.Leave;
using HRPortal.Application.DTOs.Timesheets;
using HRPortal.Domain.Entities.Identity;
using HRPortal.Domain.Entities.Organization;
using HRPortal.Domain.Entities.Leave;
using HRPortal.Domain.Entities.Timesheet;

namespace HRPortal.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Employee mappings
        CreateMap<CreateEmployeeRequest, Employee>();
        CreateMap<UpdateEmployeeRequest, Employee>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        CreateMap<Employee, EmployeeDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department!.Name))
            .ForMember(dest => dest.JobTitleName, opt => opt.MapFrom(src => src.JobTitle!.Title))
            .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? src.Manager.FullName : null))
            .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location!.Name))
            .ForMember(dest => dest.ShiftName, opt => opt.MapFrom(src => src.Shift!.Name));

        // Leave mappings
        CreateMap<CreateLeaveRequestRequest, LeaveRequest>();
        CreateMap<LeaveRequest, LeaveRequestDto>()
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
            .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType.Name));

        CreateMap<LeaveType, LeaveTypeDto>();
        CreateMap<LeaveBalance, LeaveBalanceDto>()
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
            .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType.Name));

        // Timesheet mappings
        CreateMap<TimesheetEntry, TimesheetEntryDto>();
        CreateMap<Timesheet, TimesheetDto>()
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
            .ForMember(dest => dest.Entries, opt => opt.MapFrom(src => src.Entries));

        // User mappings
        CreateMap<ApplicationUser, UserDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName));
    }
}

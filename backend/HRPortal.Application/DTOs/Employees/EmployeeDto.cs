using HRPortal.Domain.Enums;

namespace HRPortal.Application.DTOs.Employees;

public class EmployeeDto
{
    public int Id { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public DateTime HireDate { get; set; }
    public EmploymentStatus Status { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string JobTitleName { get; set; } = string.Empty;
    public string? ManagerName { get; set; }
    public string? LocationName { get; set; }
    public decimal BaseSalary { get; set; }
    public string? ProfilePicture { get; set; }
    public string? ShiftName { get; set; }

}

public class CreateEmployeeRequest
{
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PersonalEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public string? MobileNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public MaritalStatus MaritalStatus { get; set; }
    public DateTime HireDate { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public int DepartmentId { get; set; }
    public int JobTitleId { get; set; }
    public int? ManagerId { get; set; }
    public int? LocationId { get; set; }
    public int? ShiftId { get; set; }
    public decimal BaseSalary { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelationship { get; set; }
}

public class UpdateEmployeeRequest : CreateEmployeeRequest
{
    public int Id { get; set; }
    public EmploymentStatus Status { get; set; }
    public DateTime? TerminationDate { get; set; }
}

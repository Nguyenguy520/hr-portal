using HRPortal.Domain.Common;
using HRPortal.Domain.Enums;
using HRPortal.Domain.Entities.Attendance;
using HRPortal.Domain.Entities.Timesheet;
using HRPortal.Domain.Entities.Leave;

namespace HRPortal.Domain.Entities.Organization;

public class Employee : BaseEntity
{
    // Personal Information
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
    public string? ProfilePicture { get; set; }
    
    // Address Information
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    
    // Employment Information
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public EmploymentStatus Status { get; set; } = EmploymentStatus.Active;
    public EmploymentType EmploymentType { get; set; }
    public int DepartmentId { get; set; }
    public int JobTitleId { get; set; }
    public int? ManagerId { get; set; }
    public int? LocationId { get; set; }
    public int? ShiftId { get; set; }
    
    // Compensation
    public decimal BaseSalary { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime? LastSalaryReviewDate { get; set; }
    
    // Bank Information (encrypted/masked)
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? BankRoutingNumber { get; set; }
    
    // Emergency Contact
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public string? EmergencyContactRelationship { get; set; }
    
    // System
    public string? UserId { get; set; } // Link to Identity User
    
    // Navigation Properties
    public Department Department { get; set; } = null!;
    public JobTitle JobTitle { get; set; } = null!;
    public Employee? Manager { get; set; }
    public Location? Location { get; set; }
    public Shift? Shift { get; set; }
    
    public ICollection<Employee> DirectReports { get; set; } = [];
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = [];
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = [];
    public ICollection<HRPortal.Domain.Entities.Attendance.Attendance> AttendanceRecords { get; set; } = [];
    public ICollection<HRPortal.Domain.Entities.Timesheet.Timesheet> Timesheets { get; set; } = [];
    
    public string FullName => $"{FirstName} {LastName}";
}

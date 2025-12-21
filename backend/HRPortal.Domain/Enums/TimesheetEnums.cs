namespace HRPortal.Domain.Enums;

public enum TimesheetStatus
{
    Draft = 0,
    Submitted = 1,
    Approved = 2,
    Rejected = 3,
    Locked = 4
}

public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    Late = 3,
    WorkFromHome = 4,
    OnLeave = 5,
    Holiday = 6
}

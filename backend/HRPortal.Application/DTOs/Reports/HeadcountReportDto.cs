namespace HRPortal.Application.DTOs.Reports;

public class HeadcountReportDto
{
    public string ReportTitle { get; set; } = string.Empty;
    public DateTime AsOfDate { get; set; }
    public int TotalEmployees { get; set; }
    public List<DepartmentHeadcountDto> DepartmentBreakdown { get; set; } = [];
    public List<JobTitleHeadcountDto> JobTitleBreakdown { get; set; } = [];
}

public class DepartmentHeadcountDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal Percentage { get; set; }
}

public class JobTitleHeadcountDto
{
    public int JobTitleId { get; set; }
    public string JobTitleName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal Percentage { get; set; }
}

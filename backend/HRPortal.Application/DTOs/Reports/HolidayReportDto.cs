namespace HRPortal.Application.DTOs.Reports;

public class HolidayReportDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public bool IsRecurring { get; set; }
    public string DayOfWeek { get; set; } = string.Empty;
}

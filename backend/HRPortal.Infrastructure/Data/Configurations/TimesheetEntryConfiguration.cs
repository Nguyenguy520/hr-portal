using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Timesheet;

namespace HRPortal.Infrastructure.Data.Configurations;

public class TimesheetEntryConfiguration : IEntityTypeConfiguration<TimesheetEntry>
{
    public void Configure(EntityTypeBuilder<TimesheetEntry> builder)
    {
        builder.HasKey(te => te.Id);
        
        builder.Property(te => te.ProjectName)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(te => te.TaskDescription)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(te => te.Hours)
            .HasPrecision(5, 2);
        
        builder.Property(te => te.Notes)
            .HasMaxLength(1000);
        
        // Relationships
// TimesheetEntryConfiguration.cs
builder.HasOne(te => te.Timesheet)
    .WithMany(t => t.Entries) // <- was TimesheetEntries
    .HasForeignKey(te => te.TimesheetId)
    .OnDelete(DeleteBehavior.Cascade);

    }
}

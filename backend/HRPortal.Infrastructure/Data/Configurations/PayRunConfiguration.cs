using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Payroll;

namespace HRPortal.Infrastructure.Data.Configurations;

public class PayRunConfiguration : IEntityTypeConfiguration<PayRun>
{
    public void Configure(EntityTypeBuilder<PayRun> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.PayRunNumber)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(p => p.TotalGrossPay)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.TotalDeductions)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.TotalNetPay)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.Notes)
            .HasMaxLength(1000);
        
        // Indexes
        builder.HasIndex(p => p.PayRunNumber).IsUnique();
        
        // Relationships
        builder.HasOne(p => p.PayrollCalendar)
            .WithMany(pc => pc.PayRuns)
            .HasForeignKey(p => p.PayrollCalendarId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(p => p.ProcessedByEmployee)
            .WithMany()
            .HasForeignKey(p => p.ProcessedBy)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(p => p.ApprovedByEmployee)
            .WithMany()
            .HasForeignKey(p => p.ApprovedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Leave;

namespace HRPortal.Infrastructure.Data.Configurations;

public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
    public void Configure(EntityTypeBuilder<LeaveType> builder)
    {
        builder.HasKey(lt => lt.Id);
        
        builder.Property(lt => lt.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(lt => lt.Code)
            .IsRequired()
            .HasMaxLength(10);
        
        builder.Property(lt => lt.DefaultDays)
            .HasPrecision(5, 2);
        
        builder.Property(lt => lt.MaxDays)
            .HasPrecision(5, 2);
        
        builder.HasIndex(lt => lt.Code).IsUnique();
    }
}

public class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
{
    public void Configure(EntityTypeBuilder<LeaveBalance> builder)
    {
        builder.HasKey(lb => lb.Id);
        
        builder.Property(lb => lb.AvailableDays)
            .HasPrecision(5, 2);
        
        builder.Property(lb => lb.AccruedToDate)
            .HasPrecision(5, 2);
        
        builder.Property(lb => lb.UsedDays)
            .HasPrecision(5, 2);
        
        builder.Property(lb => lb.CarriedForwardDays)
            .HasPrecision(5, 2);
        
        builder.HasOne(lb => lb.Employee)
            .WithMany(e => e.LeaveBalances)
            .HasForeignKey(lb => lb.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(lb => lb.LeaveType)
            .WithMany(lt => lt.LeaveBalances)
            .HasForeignKey(lb => lb.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(lb => new { lb.EmployeeId, lb.LeaveTypeId, lb.Year }).IsUnique();
    }
}

public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
{
    public void Configure(EntityTypeBuilder<LeaveRequest> builder)
    {
        builder.HasKey(lr => lr.Id);
        
        builder.Property(lr => lr.Reason)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(lr => lr.DaysRequested)
            .HasPrecision(5, 2);
        
        builder.HasOne(lr => lr.Employee)
            .WithMany(e => e.LeaveRequests)
            .HasForeignKey(lr => lr.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(lr => lr.LeaveType)
            .WithMany(lt => lt.LeaveRequests)
            .HasForeignKey(lr => lr.LeaveTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

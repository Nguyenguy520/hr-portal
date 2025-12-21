using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Organization;

namespace HRPortal.Infrastructure.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(d => d.Id);
        
        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(d => d.Code)
            .IsRequired()
            .HasMaxLength(10);
        
        builder.HasIndex(d => d.Code).IsUnique();
        
        builder.HasOne(d => d.ParentDepartment)
            .WithMany(d => d.SubDepartments)
            .HasForeignKey(d => d.ParentDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class JobTitleConfiguration : IEntityTypeConfiguration<JobTitle>
{
    public void Configure(EntityTypeBuilder<JobTitle> builder)
    {
        builder.HasKey(jt => jt.Id);
        
        builder.Property(jt => jt.Title)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(jt => jt.Code)
            .IsRequired()
            .HasMaxLength(10);
        
        builder.Property(jt => jt.MinSalary)
            .HasPrecision(18, 2);
        
        builder.Property(jt => jt.MaxSalary)
            .HasPrecision(18, 2);
        
        builder.HasIndex(jt => jt.Code).IsUnique();
    }
}

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.HasKey(l => l.Id);
        
        builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(l => l.Code)
            .IsRequired()
            .HasMaxLength(10);
        
        builder.HasIndex(l => l.Code).IsUnique();
    }
}

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);
    }
}

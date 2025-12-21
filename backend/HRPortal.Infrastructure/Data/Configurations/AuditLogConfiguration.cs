using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Common;

namespace HRPortal.Infrastructure.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.UserId)
            .IsRequired()
            .HasMaxLength(450);
        
        builder.Property(a => a.UserName)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(a => a.Action)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(a => a.EntityName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(a => a.EntityId)
            .IsRequired()
            .HasMaxLength(450);
        
        builder.Property(a => a.IpAddress)
            .HasMaxLength(45);
        
        builder.Property(a => a.UserAgent)
            .HasMaxLength(500);
        
        // Indexes
        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => a.EntityName);
        builder.HasIndex(a => a.Timestamp);
    }
}

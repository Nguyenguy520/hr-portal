using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Documents;

namespace HRPortal.Infrastructure.Data.Configurations;

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.AssetNumber)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(a => a.Description)
            .HasMaxLength(1000);
        
        builder.Property(a => a.Brand)
            .HasMaxLength(100);
        
        builder.Property(a => a.Model)
            .HasMaxLength(100);
        
        builder.Property(a => a.SerialNumber)
            .HasMaxLength(100);
        
        builder.Property(a => a.PurchasePrice)
            .HasPrecision(18, 2);
        
        builder.Property(a => a.Notes)
            .HasMaxLength(1000);
        
        // Indexes
        builder.HasIndex(a => a.AssetNumber).IsUnique();
        builder.HasIndex(a => a.SerialNumber);
        
        // Relationships
        builder.HasOne(a => a.AssignedToEmployee)
            .WithMany()
            .HasForeignKey(a => a.AssignedToEmployeeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

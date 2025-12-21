using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Performance;

namespace HRPortal.Infrastructure.Data.Configurations;

public class ReviewCycleConfiguration : IEntityTypeConfiguration<ReviewCycle>
{
    public void Configure(EntityTypeBuilder<ReviewCycle> builder)
    {
        builder.HasKey(rc => rc.Id);
        
        builder.Property(rc => rc.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(rc => rc.Description)
            .HasMaxLength(1000);
        
        // Indexes
        builder.HasIndex(rc => rc.Name);
        builder.HasIndex(rc => rc.IsActive);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Performance;

namespace HRPortal.Infrastructure.Data.Configurations;

public class GoalConfiguration : IEntityTypeConfiguration<Goal>
{
    public void Configure(EntityTypeBuilder<Goal> builder)
    {
        builder.HasKey(g => g.Id);
        
        builder.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(g => g.Description)
            .IsRequired()
            .HasMaxLength(1000);
        
        builder.Property(g => g.SuccessCriteria)
            .HasMaxLength(1000);
        
        builder.Property(g => g.TargetValue)
            .HasPrecision(18, 2);
        
        builder.Property(g => g.ActualValue)
            .HasPrecision(18, 2);
        
        builder.Property(g => g.Notes)
            .HasMaxLength(1000);
        
        // Relationships
        builder.HasOne(g => g.Employee)
            .WithMany()
            .HasForeignKey(g => g.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(g => g.ReviewCycle)
            .WithMany(rc => rc.Goals)
            .HasForeignKey(g => g.ReviewCycleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class GoalReviewConfiguration : IEntityTypeConfiguration<GoalReview>
{
    public void Configure(EntityTypeBuilder<GoalReview> builder)
    {
        builder.HasKey(gr => gr.Id);
        
        builder.Property(gr => gr.Rating)
            .HasPrecision(3, 2);
        
        builder.Property(gr => gr.Comments)
            .HasMaxLength(1000);
        
        // Relationships
        builder.HasOne(gr => gr.Goal)
            .WithMany(g => g.GoalReviews)
            .HasForeignKey(gr => gr.GoalId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(gr => gr.Reviewer)
            .WithMany()
            .HasForeignKey(gr => gr.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

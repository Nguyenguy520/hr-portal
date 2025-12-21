using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HRPortal.Domain.Entities.Recruitment;

namespace HRPortal.Infrastructure.Data.Configurations;

public class ApplicantConfiguration : IEntityTypeConfiguration<Applicant>
{
    public void Configure(EntityTypeBuilder<Applicant> builder)
    {
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(a => a.LastName)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(256);
        
        builder.Property(a => a.PhoneNumber)
            .HasMaxLength(20);
        
        builder.Property(a => a.ResumeUrl)
            .HasMaxLength(500);
        
        builder.Property(a => a.CoverLetterUrl)
            .HasMaxLength(500);
        
        builder.Property(a => a.Notes)
            .HasMaxLength(1000);
        
        builder.Property(a => a.ExpectedSalary)
            .HasPrecision(18, 2);
        
        builder.Property(a => a.LinkedInUrl)
            .HasMaxLength(500);
        
        builder.Property(a => a.PortfolioUrl)
            .HasMaxLength(500);
        
        // Indexes
        builder.HasIndex(a => a.Email);
        builder.HasIndex(a => a.ApplicationDate);
        
        // Relationships
        builder.HasOne(a => a.JobPosting)
            .WithMany(jp => jp.Applicants)
            .HasForeignKey(a => a.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.HasKey(i => i.Id);
        
        builder.Property(i => i.Location)
            .HasMaxLength(200);
        
        builder.Property(i => i.MeetingLink)
            .HasMaxLength(500);
        
        builder.Property(i => i.Notes)
            .HasMaxLength(1000);
        
        builder.Property(i => i.Rating)
            .HasPrecision(3, 2);
        
        builder.Property(i => i.Feedback)
            .HasMaxLength(2000);
        
        // Indexes
        builder.HasIndex(i => i.ScheduledDate);
        
        // Relationships
        builder.HasOne(i => i.Applicant)
            .WithMany(a => a.Interviews)
            .HasForeignKey(i => i.ApplicantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

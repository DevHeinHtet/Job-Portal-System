using JobPortalSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobPortalSystem.Infrastructure.Persistence.Configurations
{
    public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure(EntityTypeBuilder<JobApplication> builder)
        {
            builder.ToTable("JobApplications");

            builder.HasKey(ja => ja.Id);

            builder.Property(ja => ja.Id)
                .HasColumnName("Id")
                .IsRequired();

            builder.Property(ja => ja.JobId)
                .HasColumnName("JobId")
                .IsRequired();

            builder.Property(ja => ja.JobSeekerId)
                .HasColumnName("JobSeekerId")
                .IsRequired();

            builder.Property(ja => ja.ResumePath)
                .HasColumnName("ResumePath")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(ja => ja.Status)
                .HasColumnName("Status")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(ja => ja.AppliedDate)
                .HasColumnName("AppliedDate")
                .IsRequired();

            // Relationships
            builder.HasOne(ja => ja.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ja => ja.JobSeeker)
                .WithMany(u => u.Applications)
                .HasForeignKey(ja => ja.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ja => ja.Interview)
                .WithOne(i => i.Application)
                .HasForeignKey<Interview>(i => i.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(ja => ja.JobId);
            builder.HasIndex(ja => ja.JobSeekerId);
            builder.HasIndex(ja => ja.Status);
            builder.HasIndex(ja => ja.AppliedDate);

            // Unique constraint to prevent duplicate applications from same user for same job
            builder.HasIndex(ja => new { ja.JobId, ja.JobSeekerId })
                .IsUnique();
        }
    }
}

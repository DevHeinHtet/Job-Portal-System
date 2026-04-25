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
    public class InterviewConfiguration : IEntityTypeConfiguration<Interview>
    {
        public void Configure(EntityTypeBuilder<Interview> builder)
        {
            builder.ToTable("Interviews");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Id)
                .HasColumnName("Id")
                .IsRequired();

            builder.Property(i => i.ApplicationId)
                .HasColumnName("ApplicationId")
                .IsRequired();

            builder.Property(i => i.ScheduleDate)
                .HasColumnName("ScheduleDate")
                .IsRequired();

            builder.Property(i => i.Type)
                .HasColumnName("Type")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(i => i.Status)
                .HasColumnName("Status")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(i => i.MeetingLink)
                .HasColumnName("MeetingLink")
                .HasMaxLength(500);

            builder.Property(i => i.Location)
                .HasColumnName("Location")
                .HasMaxLength(200);

            builder.Property(i => i.Outcome)
                .HasColumnName("Outcome")
                .HasConversion<int>();

            // Relationships
            builder.HasOne(i => i.Application)
                .WithOne(ja => ja.Interview)
                .HasForeignKey<Interview>(i => i.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

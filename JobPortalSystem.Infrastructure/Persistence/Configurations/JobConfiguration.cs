using JobPortalSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortalSystem.Infrastructure.Persistence.Configurations
{
    public class JobConfiguration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.ToTable("Jobs");

            builder.HasKey(j => j.Id);

            builder.Property(j => j.Id)
                .HasColumnName("Id")
                .IsRequired();

            builder.Property(j => j.EmployerId)
                .HasColumnName("EmployerId")
                .IsRequired();

            builder.Property(j => j.Title)
                .HasColumnName("Title")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(j => j.Description)
                .HasColumnName("Description")
                .HasMaxLength(4000)
                .IsRequired();

            builder.Property(j => j.Status)
                .HasColumnName("Status")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(j => j.ExpirationDate)
                .HasColumnName("ExpirationDate")
                .IsRequired();

            // Configure Location as an owned entity (value object)
            builder.OwnsOne(j => j.Location, location =>
            {
                location.Property(l => l.City)
                    .HasColumnName("City")
                    .HasMaxLength(100)
                    .IsRequired();

                location.Property(l => l.State)
                    .HasColumnName("State")
                    .HasMaxLength(100)
                    .IsRequired();

                location.Property(l => l.Country)
                    .HasColumnName("Country")
                    .HasMaxLength(100)
                    .IsRequired();

                location.HasIndex(l => l.City);
                location.HasIndex(l => l.Country);
            });

            // Relationships
            builder.HasOne(j => j.Employer)
                .WithMany(u => u.Jobs)
                .HasForeignKey(j => j.EmployerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(j => j.Categories)
                .WithMany(c => c.Jobs)
                .UsingEntity(j => j.ToTable("JobCategories"));

            builder.HasMany(j => j.Applications)
                .WithOne(ja => ja.Job)
                .HasForeignKey(ja => ja.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(j => j.EmployerId);
            builder.HasIndex(j => j.Status);
            builder.HasIndex(j => j.ExpirationDate);
        }
    }
}

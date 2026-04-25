using JobPortalSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JobPortalSystem.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .HasColumnName("Id")
                .IsRequired();

            builder.Property(u => u.Email)
                .HasColumnName("Email")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(u => u.PasswordHash)
                .HasColumnName("PasswordHash")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(u => u.FirstName)
                .HasColumnName("FirstName")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.LastName)
                .HasColumnName("LastName")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.PhoneNumber)
                .HasColumnName("PhoneNumber")
                .HasMaxLength(20);

            builder.Property(u => u.Role)
                .HasColumnName("Role")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(u => u.IsActive)
                .HasColumnName("IsActive")
                .IsRequired();

            builder.Property(u => u.TwoFactorEnabled)
                .HasColumnName("TwoFactorEnabled")
                .IsRequired();

            builder.Property(u => u.TwoFactorSecretKey)
                .HasColumnName("TwoFactorSecretKey")
                .HasMaxLength(200);

            builder.Property(u => u.LastLoginAt)
                .HasColumnName("LastLoginAt");

            // Relationships
            builder.HasMany(u => u.Jobs)
                .WithOne(j => j.Employer)
                .HasForeignKey(j => j.EmployerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Applications)
                .WithOne(ja => ja.JobSeeker)
                .HasForeignKey(ja => ja.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.HasIndex(u => u.PhoneNumber);
            builder.HasIndex(u => u.Role);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RMS.Domain.Entities;

namespace RMS.Infrastructure.Persistence.Configurations;

public class ResumeConfiguration
    : IEntityTypeConfiguration<Resume>
{
    public void Configure(
        EntityTypeBuilder<Resume> builder)
    {
        builder.ToTable("Resumes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.StorageKey)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.UploadedAtUtc)
            .IsRequired();

        builder.HasOne<JobApplication>()
            .WithOne()
            .HasForeignKey<Resume>(
                x => x.JobApplicationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.StorageKey)
            .IsUnique();
    }
}
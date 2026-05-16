using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class ImamApplicationConfiguration : IEntityTypeConfiguration<ImamApplication>
{
    public void Configure(EntityTypeBuilder<ImamApplication> builder)
    {
        builder.ToTable("imam_applications", "hiring");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityColumn();

        builder.Property(x => x.PostId)
            .HasColumnName("post_id")
            .IsRequired();

        builder.Property(x => x.ApplicantName)
            .HasColumnName("applicant_name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ApplicantEmail)
            .HasColumnName("applicant_email")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Phone)
            .HasColumnName("phone")
            .HasMaxLength(30);

        builder.Property(x => x.CoverLetter)
            .HasColumnName("cover_letter")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.AppliedAt)
            .HasColumnName("applied_at")
            .IsRequired();
    }
}

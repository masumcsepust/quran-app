using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class ImamHiringPostConfiguration : IEntityTypeConfiguration<ImamHiringPost>
{
    public void Configure(EntityTypeBuilder<ImamHiringPost> builder)
    {
        builder.ToTable("imam_hiring_posts", "hiring");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityColumn();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.MosqueName)
            .HasColumnName("mosque_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.City)
            .HasColumnName("city")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Country)
            .HasColumnName("country")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired();

        builder.Property(x => x.Requirements)
            .HasColumnName("requirements")
            .IsRequired();

        builder.Property(x => x.SalaryRange)
            .HasColumnName("salary_range")
            .HasMaxLength(100);

        builder.Property(x => x.ContactEmail)
            .HasColumnName("contact_email")
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.Property(x => x.PostedAt)
            .HasColumnName("posted_at")
            .IsRequired();

        builder.HasMany(x => x.Applications)
            .WithOne(x => x.Post)
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

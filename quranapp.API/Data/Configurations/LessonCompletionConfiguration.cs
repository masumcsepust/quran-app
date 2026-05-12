using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class LessonCompletionConfiguration : IEntityTypeConfiguration<LessonCompletion>
{
    public void Configure(EntityTypeBuilder<LessonCompletion> builder)
    {
        builder.ToTable("lesson_completion", "learning");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("lesson_completion_id");

        builder.Property(x => x.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(x => x.ContentId)
            .HasColumnName("content_id")
            .IsRequired();

        builder.Property(x => x.CompletedAt)
            .HasColumnName("completed_at")
            .IsRequired();

        // Each user can only complete a given lesson once
        builder.HasIndex(x => new { x.UserId, x.ContentId }).IsUnique();
    }
}

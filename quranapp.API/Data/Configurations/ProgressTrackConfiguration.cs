using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class ProgressTrackConfiguration : IEntityTypeConfiguration<ProgressTrack>
{
    public void Configure(EntityTypeBuilder<ProgressTrack> builder)
    {
        builder.ToTable("progress_track", "learning");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("progress_track_id");

        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();

        builder.Property(x => x.TotalXp).HasColumnName("total_xp").IsRequired();

        builder.Property(x => x.CompletedLessonsCount).HasColumnName("completed_lessons_count").IsRequired();

        builder.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("ux_progress_track_user_id");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_progress_track_user")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

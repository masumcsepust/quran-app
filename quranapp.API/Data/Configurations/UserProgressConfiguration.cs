using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class UserProgressConfiguration : IEntityTypeConfiguration<UserProgress>
{
    public void Configure(EntityTypeBuilder<UserProgress> builder)
    {
        builder.ToTable("user_progress", "learning");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("user_progress_id");

        builder.Property(x => x.UserId).HasColumnName("user_id").IsRequired();

        builder.Property(x => x.CurrentStreakDays).HasColumnName("current_streak_days").IsRequired();

        builder.Property(x => x.LastActivityDate).HasColumnName("last_activity_date_utc");

        builder.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("ux_user_progress_user_id");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_user_progress_user")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

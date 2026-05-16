using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class ImamPostReviewConfiguration : IEntityTypeConfiguration<ImamPostReview>
{
    public void Configure(EntityTypeBuilder<ImamPostReview> builder)
    {
        builder.ToTable("imam_post_reviews", "hiring");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").UseIdentityColumn();
        builder.Property(x => x.PostId).HasColumnName("post_id").IsRequired();
        builder.Property(x => x.ReviewerName).HasColumnName("reviewer_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Rating).HasColumnName("rating").IsRequired();
        builder.Property(x => x.ReviewText).HasColumnName("review_text").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasOne(x => x.Post)
            .WithMany(x => x.Reviews)
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

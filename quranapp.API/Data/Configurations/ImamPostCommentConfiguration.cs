using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class ImamPostCommentConfiguration : IEntityTypeConfiguration<ImamPostComment>
{
    public void Configure(EntityTypeBuilder<ImamPostComment> builder)
    {
        builder.ToTable("imam_post_comments", "hiring");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").UseIdentityColumn();
        builder.Property(x => x.PostId).HasColumnName("post_id").IsRequired();
        builder.Property(x => x.AuthorName).HasColumnName("author_name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.AuthorEmail).HasColumnName("author_email").HasMaxLength(256);
        builder.Property(x => x.Content).HasColumnName("content").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasOne(x => x.Post)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

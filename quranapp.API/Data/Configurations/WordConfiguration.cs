using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations
{
    public class WordConfiguration : IEntityTypeConfiguration<Word>
    {
        public void Configure(EntityTypeBuilder<Word> builder)
        {
            builder.ToTable("word", "quran");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasColumnName("word_id");

            builder.Property(x => x.VerseId)
                .HasColumnName("verse_id")
                .IsRequired();

            builder.Property(x => x.WordOrdered)
                .HasColumnName("word_ordered")
                .IsRequired();

            builder.Property(x => x.TextAr)
                .HasColumnName("text_ar")
                .IsRequired();

            builder.Property(x => x.TextBn)
                .HasColumnName("text_bn")
                .HasDefaultValue("");

            builder.Property(x => x.TextEn)
                .HasColumnName("text_en")
                .HasDefaultValue("");

            builder.HasOne<Ayah>()
                .WithMany(a => a.Words)
                .HasForeignKey(w => w.VerseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(w => new { w.VerseId, w.WordOrdered }).IsUnique();
        }
    }
}
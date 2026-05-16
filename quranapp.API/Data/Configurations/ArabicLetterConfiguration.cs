using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class ArabicLetterConfiguration : IEntityTypeConfiguration<ArabicLetter>
{
    public void Configure(EntityTypeBuilder<ArabicLetter> builder)
    {
        builder.ToTable("arabic_letters", "pronunciation");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityColumn();

        builder.Property(x => x.LetterName)
            .HasColumnName("letter_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ArabicChar)
            .HasColumnName("arabic_char")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.AudioUrl)
            .HasColumnName("audio_url")
            .HasMaxLength(500)
            .IsRequired();

        // Maps to PostgreSQL jsonb — EF stores/retrieves as raw JSON text
        builder.Property(x => x.VisemeTimelineJson)
            .HasColumnName("viseme_timeline")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasData(
            new ArabicLetter
            {
                Id = 1,
                LetterName = "Alif",
                ArabicChar = "ا",
                AudioUrl = "/assets/audio/alif.mp3",
                VisemeTimelineJson = """
                [
                    {"start": 0.00, "end": 0.13, "mouth": "wide_aa"},
                    {"start": 0.13, "end": 0.27, "mouth": "open"},
                    {"start": 0.27, "end": 0.41, "mouth": "open"},
                    {"start": 0.41, "end": 1.36, "mouth": "idle"},
                    {"start": 1.36, "end": 1.41, "mouth": "open"},
                    {"start": 1.41, "end": 1.46, "mouth": "open"},
                    {"start": 1.46, "end": 1.67, "mouth": "open"},
                    {"start": 1.67, "end": 2.07, "mouth": "idle"},
                    {"start": 2.31, "end": 2.38, "mouth": "wide_aa"},
                    {"start": 2.63, "end": 2.71, "mouth": "idle"},
                    {"start": 3.65, "end": 3.70, "mouth": "wide_aa"},
                    {"start": 3.70, "end": 3.84, "mouth": "bite"},
                    {"start": 3.84, "end": 4.05, "mouth": "open"},
                    {"start": 4.05, "end": 4.54, "mouth": "idle"},
                    {"start": 5.88, "end": 5.93, "mouth": "wide_aa"},
                    {"start": 5.93, "end": 6.07, "mouth": "open"},
                    {"start": 6.07, "end": 6.28, "mouth": "open"},
                    {"start": 6.28, "end": 6.59, "mouth": "idle"}
                ]
                """
            },
            new ArabicLetter
            {
                Id = 2,
                LetterName = "Ba",
                ArabicChar = "ب",
                AudioUrl = "/assets/audio/ba.mp3",
                VisemeTimelineJson = """
                [
                  {"start":0.00,"end":0.20,"mouth":"idle"},
                  {"start":0.20,"end":0.40,"mouth":"round"},
                  {"start":0.40,"end":0.80,"mouth":"open"},
                  {"start":0.80,"end":1.10,"mouth":"open"},
                  {"start":1.10,"end":1.50,"mouth":"idle"}
                ]
                """
            },
            new ArabicLetter
            {
                Id = 3,
                LetterName = "Meem",
                ArabicChar = "م",
                AudioUrl = "/assets/audio/meem.mp3",
                VisemeTimelineJson = """
                [
                  {"start":0.00,"end":0.20,"mouth":"idle"},
                  {"start":0.20,"end":0.55,"mouth":"round"},
                  {"start":0.55,"end":0.90,"mouth":"idle"},
                  {"start":0.90,"end":1.20,"mouth":"open"},
                  {"start":1.20,"end":1.60,"mouth":"idle"}
                ]
                """
            },
            new ArabicLetter
            {
                Id = 4,
                LetterName = "Nun",
                ArabicChar = "ن",
                AudioUrl = "/assets/audio/nun.mp3",
                VisemeTimelineJson = """
                [
                  {"start":0.00,"end":0.20,"mouth":"idle"},
                  {"start":0.20,"end":0.50,"mouth":"open"},
                  {"start":0.50,"end":0.85,"mouth":"wide_aa"},
                  {"start":0.85,"end":1.20,"mouth":"idle"}
                ]
                """
            },
            new ArabicLetter
            {
                Id = 5,
                LetterName = "Fa",
                ArabicChar = "ف",
                AudioUrl = "/assets/audio/fa.mp3",
                VisemeTimelineJson = """
                [
                  {"start":0.00,"end":0.20,"mouth":"idle"},
                  {"start":0.20,"end":0.45,"mouth":"bite"},
                  {"start":0.45,"end":0.80,"mouth":"open"},
                  {"start":0.80,"end":1.20,"mouth":"idle"}
                ]
                """
            },
            new ArabicLetter
            {
                Id = 6,
                LetterName = "Waw",
                ArabicChar = "و",
                AudioUrl = "/assets/audio/waw.mp3",
                VisemeTimelineJson = """
                [
                  {"start":0.00,"end":0.20,"mouth":"idle"},
                  {"start":0.20,"end":0.55,"mouth":"round"},
                  {"start":0.55,"end":0.90,"mouth":"round"},
                  {"start":0.90,"end":1.30,"mouth":"open"},
                  {"start":1.30,"end":1.70,"mouth":"idle"}
                ]
                """
            }
        );
    }
}

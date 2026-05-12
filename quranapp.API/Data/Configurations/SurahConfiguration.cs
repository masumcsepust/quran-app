using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class SurahConfiguration : IEntityTypeConfiguration<Surah>
{
    public void Configure(EntityTypeBuilder<Surah> builder)
    {
        builder.ToTable("surah", "quran");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("surah_id");

        builder.Property(x => x.Number)
            .HasColumnName("number")
            .IsRequired();

        builder.Property(x => x.ArabicName)
            .HasColumnName("arabic_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.NameTransliterated)
            .HasColumnName("name_transliterated")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.NameTranslation)
            .HasColumnName("name_translation")
            .HasMaxLength(200)
            .IsRequired();
            
        builder.Property(x => x.NameTranslationBn)
            .HasColumnName("name_translation_bn")
            .HasMaxLength(200)
            .HasDefaultValue("");

        builder.Property(x => x.TotalAyahs)
            .HasColumnName("total_ayahs")
            .IsRequired();

        builder.Property(x => x.RevealationType)
            .HasColumnName("revelation_type")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.JuzNumber)
            .HasColumnName("juz_number")
            .IsRequired();

        builder.HasIndex(x => x.Number).IsUnique();

        builder.HasData(
            new Surah { Id = 1,  Number = 1,   ArabicName = "الفاتحة",  NameTransliterated = "Al-Fatiha",  NameTranslation = "The Opening",     NameTranslationBn = "সূচনা",       TotalAyahs = 7,   RevealationType = "Meccan",  JuzNumber = 1 },
            new Surah { Id = 2,  Number = 2,   ArabicName = "البقرة",   NameTransliterated = "Al-Baqarah", NameTranslation = "The Cow",          NameTranslationBn = "গাভী",        TotalAyahs = 286, RevealationType = "Medinan", JuzNumber = 1 },
            new Surah { Id = 3,  Number = 3,   ArabicName = "آل عمران", NameTransliterated = "Ali 'Imran", NameTranslation = "Family of Imran",  NameTranslationBn = "ইমরানের পরিবার", TotalAyahs = 200, RevealationType = "Medinan", JuzNumber = 3 },
            new Surah { Id = 4,  Number = 4,   ArabicName = "النساء",   NameTransliterated = "An-Nisa",    NameTranslation = "The Women",        NameTranslationBn = "নারী",        TotalAyahs = 176, RevealationType = "Medinan", JuzNumber = 4 },
            new Surah { Id = 5,  Number = 5,   ArabicName = "المائدة",  NameTransliterated = "Al-Ma'idah", NameTranslation = "The Table Spread", NameTranslationBn = "খাদ্য পরিবেশিত টেবিল", TotalAyahs = 120, RevealationType = "Medinan", JuzNumber = 6 },
            new Surah { Id = 6,  Number = 6,   ArabicName = "الأنعام",  NameTransliterated = "Al-An'am",   NameTranslation = "The Cattle",       NameTranslationBn = "গবাদি পশু",    TotalAyahs = 165, RevealationType = "Meccan",  JuzNumber = 7 },
            new Surah { Id = 7,  Number = 7,   ArabicName = "الأعراف",  NameTransliterated = "Al-A'raf",   NameTranslation = "The Heights",      NameTranslationBn = "উঁচু স্থান",   TotalAyahs = 206, RevealationType = "Meccan",  JuzNumber = 8 },
            new Surah { Id = 8,  Number = 8,   ArabicName = "الأنفال",  NameTransliterated = "Al-Anfal",   NameTranslation = "The Spoils of War", NameTranslationBn = "যুদ্ধলব্ধ সম্পদ", TotalAyahs = 75,  RevealationType = "Medinan", JuzNumber = 9 },
            new Surah { Id = 9,  Number = 9,   ArabicName = "التوبة",   NameTransliterated = "At-Tawbah",  NameTranslation = "The Repentance",   NameTranslationBn = "তওবা",        TotalAyahs = 129, RevealationType = "Medinan", JuzNumber = 10 },
            new Surah { Id = 10, Number = 10,  ArabicName = "يونس",     NameTransliterated = "Yunus",      NameTranslation = "Jonah",            NameTranslationBn = "ইউনুস",       TotalAyahs = 109, RevealationType = "Meccan",  JuzNumber = 11 },
            new Surah { Id = 11, Number = 11,  ArabicName = "هود",      NameTransliterated = "Hud",        NameTranslation = "Hud",              NameTranslationBn = "হুদ",         TotalAyahs = 123, RevealationType = "Meccan",  JuzNumber = 11 },
            new Surah { Id = 12, Number = 12,  ArabicName = "يوسف",     NameTransliterated = "Yusuf",      NameTranslation = "Joseph",           NameTranslationBn = "ইউসুফ",       TotalAyahs = 111, RevealationType = "Meccan",  JuzNumber = 12 },
            new Surah { Id = 36, Number = 36,  ArabicName = "يس",       NameTransliterated = "Ya-Sin",     NameTranslation = "Ya Sin",           NameTranslationBn = "ইয়াসীন",      TotalAyahs = 83,  RevealationType = "Meccan",  JuzNumber = 22 },
            new Surah { Id = 67, Number = 67,  ArabicName = "الملك",    NameTransliterated = "Al-Mulk",    NameTranslation = "The Sovereignty",  NameTranslationBn = "রাজত্ব",      TotalAyahs = 30,  RevealationType = "Meccan",  JuzNumber = 29 },
            new Surah { Id = 112, Number = 112, ArabicName = "الإخلاص", NameTransliterated = "Al-Ikhlas",  NameTranslation = "Sincerity",        NameTranslationBn = "একনিষ্ঠতা",    TotalAyahs = 4,   RevealationType = "Meccan",  JuzNumber = 30 },
            new Surah { Id = 113, Number = 113, ArabicName = "الفلق",   NameTransliterated = "Al-Falaq",   NameTranslation = "The Daybreak",     NameTranslationBn = "ঊষা",         TotalAyahs = 5,   RevealationType = "Meccan",  JuzNumber = 30 },
            new Surah { Id = 114, Number = 114, ArabicName = "الناس",   NameTransliterated = "An-Nas",     NameTranslation = "Mankind",          NameTranslationBn = "মানবজাতি",    TotalAyahs = 6,   RevealationType = "Meccan",  JuzNumber = 30 }
        );
    }
}

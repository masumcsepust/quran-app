using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class LearningContentConfiguration : IEntityTypeConfiguration<LearningContent>
{
    public void Configure(EntityTypeBuilder<LearningContent> builder)
    {
        builder.ToTable("learning_content", "learning");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("learning_content_id");

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(200)
            .IsRequired();
            
        builder.Property(x => x.TitleBn)
            .HasColumnName("title_bn")
            .HasMaxLength(200)
            .HasDefaultValue("");
            
        builder.Property(x => x.TitleAr)
            .HasColumnName("title_ar")
            .HasMaxLength(200)
            .HasDefaultValue("");

        builder.Property(x => x.ArabicText)
            .HasColumnName("arabic_text")
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired();
            
        builder.Property(x => x.DescriptionBn)
            .HasColumnName("description_bn")
            .HasDefaultValue("");
            
        builder.Property(x => x.DescriptionAr)
            .HasColumnName("description_ar")
            .HasDefaultValue("");

        builder.Property(x => x.RewardXp)
            .HasColumnName("reward_xp")
            .IsRequired();

        builder.Property(x => x.IsPremium)
            .HasColumnName("is_premium")
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasData(
            new LearningContent
            {
                Id = 1,
                Title = "Ba — ب",
                TitleBn = "বা — ب",
                TitleAr = "الباء — ب",
                ArabicText = "بَاءٌ",
                Description = "Master the letter Ba: its articulation point, essential Ghunnah, and Qalqalah rules in context.",
                DescriptionBn = "বা অক্ষরটি আয়ত্ত করুন: এর উচ্চারণের স্থান, প্রয়োজনীয় গুন্নাহ এবং কলকলাহ নিয়মাবলী।",
                DescriptionAr = "إتقان حرف الباء: مخرج الحرف، الغنة الأساسية، وأحكام القلقلة.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 2,
                Title = "Meem — م",
                TitleBn = "মীম — م",
                TitleAr = "الميم — م",
                ArabicText = "مِيمٌ",
                Description = "Study Meem's nasal resonance, Idghaam Shafawi, and Ikhfaa Shafawi with Waw.",
                DescriptionBn = "মীমের নাসিক্য অনুরণন, ইদগাম শাফাওয়ী এবং ইখফা শাফাওয়ী অধ্যয়ন করুন।",
                DescriptionAr = "دراسة صدى الميم، الإدغام الشفوي، والإخفاء الشفوي.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 3,
                Title = "Qaf — ق",
                TitleBn = "ক্বাফ — ق",
                TitleAr = "القاف — ق",
                ArabicText = "قَافٌ",
                Description = "Deep throat Qaf: its Qalqalah, elongation rules, and distinction from Kaf.",
                DescriptionBn = "গভীর কন্ঠনালীর ক্বাফ: এর কলকলাহ, দীর্ঘায়িত করার নিয়ম এবং কাফ থেকে পার্থক্য।",
                DescriptionAr = "القاف العميقة: قلقلتها، أحكام المد، والتمييز بينها وبين الكاف.",
                RewardXp = 30,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 4,
                Title = "Ain — ع",
                TitleBn = "আইন — ع",
                TitleAr = "العين — ع",
                ArabicText = "عَيْنٌ",
                Description = "Pharyngeal Ain: correct constriction, vowel qualities, and common recitation mistakes.",
                DescriptionBn = "গলনালীর আইন: সঠিক সংকোচন, স্বরবর্ণের গুণাবলী এবং সাধারণ তিলাওয়াতের ভুল।",
                DescriptionAr = "العين الحلقية: الانقباض الصحيح، صفات الحروف المتحركة، وأخطاء التلاوة الشائعة.",
                RewardXp = 30,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 5,
                Title = "Kha — خ",
                TitleBn = "খা — خ",
                TitleAr = "الخاء — خ",
                ArabicText = "خَاءٌ",
                Description = "Velar Kha: its distinctive fricative quality and application in Quran recitation.",
                DescriptionBn = "কোমল তালব্যের খা: এর স্বতন্ত্র ঘর্ষণজনিত গুণ এবং কুরআন তিলাওয়াতে এর প্রয়োগ।",
                DescriptionAr = "الخاء اللهوية: صفتها الاحتكاكية المميزة وتطبيقها في تلاوة القرآن.",
                RewardXp = 30,
                IsPremium = true
            }
        );
    }
}

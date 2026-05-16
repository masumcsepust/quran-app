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

            // ── Existing lessons (IDs 1–5 unchanged) ──────────────────────────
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
            },

            // ── All 28 Arabic letters in abjad order ──────────────────────────
            new LearningContent
            {
                Id = 6,
                Title = "Alif — ا",
                TitleBn = "আলিফ — ا",
                TitleAr = "الألف — ا",
                ArabicText = "أَلِفٌ",
                Description = "The first letter: Alif's role as a carrier of hamza, its Madd elongation, and glottal stop.",
                DescriptionBn = "প্রথম অক্ষর: হামজার বাহক হিসেবে আলিফের ভূমিকা, এর মাদ্দ দীর্ঘায়িতকরণ এবং গলনালীয় থামা।",
                DescriptionAr = "الحرف الأول: دور الألف كحامل للهمزة، ومدها، والوقف الحلقي.",
                RewardXp = 15,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 7,
                Title = "Ta — ت",
                TitleBn = "তা — ت",
                TitleAr = "التاء — ت",
                ArabicText = "تَاءٌ",
                Description = "Dental Ta: articulation from the tip of the tongue, its Idghaam and Ikhfaa contexts.",
                DescriptionBn = "দন্ত্য তা: জিহ্বার আগা থেকে উচ্চারণ, এর ইদগাম এবং ইখফা প্রসঙ্গ।",
                DescriptionAr = "التاء الأسنانية: المخرج من طرف اللسان، وأحكام الإدغام والإخفاء.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 8,
                Title = "Tha — ث",
                TitleBn = "ছা — ث",
                TitleAr = "الثاء — ث",
                ArabicText = "ثَاءٌ",
                Description = "Interdental Tha: tongue tip between teeth, its soft sound and Idghaam with Dal and Dhal.",
                DescriptionBn = "আন্তদন্ত্য ছা: দাঁতের মধ্যে জিহ্বার আগা, এর মৃদু শব্দ এবং দাল ও ধালের সাথে ইদগাম।",
                DescriptionAr = "الثاء بين الأسنانية: طرف اللسان بين الأسنان، وإدغامها مع الدال والذال.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 9,
                Title = "Jim — ج",
                TitleBn = "জিম — ج",
                TitleAr = "الجيم — ج",
                ArabicText = "جِيمٌ",
                Description = "Palatal Jim: correct middle-tongue placement, its Qalqalah, and Madd rules.",
                DescriptionBn = "তালব্য জিম: সঠিক মধ্য-জিহ্বা অবস্থান, এর কলকলাহ এবং মাদ্দ নিয়মাবলী।",
                DescriptionAr = "الجيم الشجرية: الوضع الصحيح لوسط اللسان، وقلقلتها، وأحكام المد.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 10,
                Title = "Ha — ح",
                TitleBn = "হা — ح",
                TitleAr = "الحاء — ح",
                ArabicText = "حَاءٌ",
                Description = "Pharyngeal Ha: gentle throat constriction, distinction from Haa (ه) and Kha (خ).",
                DescriptionBn = "গলনালীয় হা: মৃদু গলনালী সংকোচন, হা (ه) এবং খা (خ) থেকে পার্থক্য।",
                DescriptionAr = "الحاء الحلقية: الانقباض اللطيف للحلق، والتمييز بينها وبين الهاء والخاء.",
                RewardXp = 25,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 11,
                Title = "Dal — د",
                TitleBn = "দাল — د",
                TitleAr = "الدال — د",
                ArabicText = "دَالٌ",
                Description = "Dental Dal: strong tip-of-tongue contact, its Qalqalah and Idghaam rules.",
                DescriptionBn = "দন্ত্য দাল: শক্তিশালী জিহ্বার আগার স্পর্শ, এর কলকলাহ এবং ইদগাম নিয়মাবলী।",
                DescriptionAr = "الدال الأسنانية: الاعتماد القوي لطرف اللسان، وأحكام القلقلة والإدغام.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 12,
                Title = "Dhal — ذ",
                TitleBn = "যাল — ذ",
                TitleAr = "الذال — ذ",
                ArabicText = "ذَالٌ",
                Description = "Interdental Dhal: voiced counterpart of Tha, its Idghaam and usage in Quran.",
                DescriptionBn = "আন্তদন্ত্য যাল: ছার কণ্ঠধ্বনিযুক্ত প্রতিরূপ, এর ইদগাম এবং কুরআনে ব্যবহার।",
                DescriptionAr = "الذال بين الأسنانية: المرادف المجهور للثاء، وإدغامها واستخدامها في القرآن.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 13,
                Title = "Ra — ر",
                TitleBn = "রা — ر",
                TitleAr = "الراء — ر",
                ArabicText = "رَاءٌ",
                Description = "Trill Ra: heavy and light forms (Tafkheem/Tarqeeq), its conditions and Madd elongation.",
                DescriptionBn = "কম্পনশীল রা: ভারী ও হালকা রূপ (তাফখিম/তারক্বিক), এর শর্তাবলী এবং মাদ্দ দীর্ঘায়িতকরণ।",
                DescriptionAr = "الراء المكررة: التفخيم والترقيق وشروطهما، وأحكام المد.",
                RewardXp = 25,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 14,
                Title = "Zay — ز",
                TitleBn = "যায় — ز",
                TitleAr = "الزاي — ز",
                ArabicText = "زَايٌ",
                Description = "Sibilant Zay: voiced S-sound, its Idghaam rules and pronunciation precision.",
                DescriptionBn = "শিসধ্বনিযুক্ত যায়: কণ্ঠধ্বনিযুক্ত স-শব্দ, এর ইদগাম নিয়মাবলী এবং উচ্চারণ সূক্ষ্মতা।",
                DescriptionAr = "الزاي الصفيرية: السين المجهورة، وأحكام الإدغام ودقة النطق.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 15,
                Title = "Sin — س",
                TitleBn = "সিন — س",
                TitleAr = "السين — س",
                ArabicText = "سِينٌ",
                Description = "Sibilant Sin: clean S-sound without hissing, Ikhfaa positions and Idghaam.",
                DescriptionBn = "শিসধ্বনিযুক্ত সিন: শিসবিহীন পরিষ্কার স-শব্দ, ইখফা অবস্থান এবং ইদগাম।",
                DescriptionAr = "السين الصفيرية: صوت السين النقي بلا صفير، ومواضع الإخفاء والإدغام.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 16,
                Title = "Shin — ش",
                TitleBn = "শিন — ش",
                TitleAr = "الشين — ش",
                ArabicText = "شِينٌ",
                Description = "Shin: palatal Sh-sound, its spreading quality (Tafashy), and Idghaam rules.",
                DescriptionBn = "শিন: তালব্য শ-শব্দ, এর বিস্তার গুণ (তাফাশি) এবং ইদগাম নিয়মাবলী।",
                DescriptionAr = "الشين: صوت الشين الشجري، وصفة التفشي، وأحكام الإدغام.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 17,
                Title = "Sad — ص",
                TitleBn = "সোয়াদ — ص",
                TitleAr = "الصاد — ص",
                ArabicText = "صَادٌ",
                Description = "Emphatic Sad: heavy pharyngealized S, its Tafkheem and distinction from Sin.",
                DescriptionBn = "জোরালো সোয়াদ: ভারী গলনালীয় স, এর তাফখিম এবং সিন থেকে পার্থক্য।",
                DescriptionAr = "الصاد المطبق: السين المفخمة، وتفخيمها، والتمييز بينها وبين السين.",
                RewardXp = 25,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 18,
                Title = "Dad — ض",
                TitleBn = "দোয়াদ — ض",
                TitleAr = "الضاد — ض",
                ArabicText = "ضَادٌ",
                Description = "The unique Dad: exclusive to Arabic, correct lateral articulation and Tafkheem.",
                DescriptionBn = "অনন্য দোয়াদ: আরবিতে বিশেষ, সঠিক পার্শ্বীয় উচ্চারণ এবং তাফখিম।",
                DescriptionAr = "الضاد الفريدة: خصيصة للعربية، المخرج الجانبي الصحيح والتفخيم.",
                RewardXp = 30,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 19,
                Title = "Taa — ط",
                TitleBn = "তোয়া — ط",
                TitleAr = "الطاء — ط",
                ArabicText = "طَاءٌ",
                Description = "Emphatic Taa: heavy pharyngealized T, its Tafkheem, Qalqalah, and Idghaam.",
                DescriptionBn = "জোরালো তোয়া: ভারী গলনালীয় ট, এর তাফখিম, কলকলাহ এবং ইদগাম।",
                DescriptionAr = "الطاء المطبق: التاء المفخمة، وتفخيمها وقلقلتها وإدغامها.",
                RewardXp = 30,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 20,
                Title = "Dha — ظ",
                TitleBn = "যোয়া — ظ",
                TitleAr = "الظاء — ظ",
                ArabicText = "ظَاءٌ",
                Description = "Emphatic Dha: pharyngealized interdental, correct heavy pronunciation and Ikhfaa.",
                DescriptionBn = "জোরালো যোয়া: গলনালীয় আন্তদন্ত্য, সঠিক ভারী উচ্চারণ এবং ইখফা।",
                DescriptionAr = "الظاء المطبق: بين الأسنانية المفخمة، والنطق الصحيح الثقيل والإخفاء.",
                RewardXp = 30,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 21,
                Title = "Ghain — غ",
                TitleBn = "গাইন — غ",
                TitleAr = "الغين — غ",
                ArabicText = "غَيْنٌ",
                Description = "Velar Ghain: voiced counterpart of Kha, its Tafkheem properties and Madd.",
                DescriptionBn = "কোমল তালব্য গাইন: খার কণ্ঠধ্বনিযুক্ত প্রতিরূপ, এর তাফখিম গুণাবলী এবং মাদ্দ।",
                DescriptionAr = "الغين اللهوية: المرادف المجهور للخاء، وخصائص التفخيم والمد.",
                RewardXp = 25,
                IsPremium = true
            },
            new LearningContent
            {
                Id = 22,
                Title = "Fa — ف",
                TitleBn = "ফা — ف",
                TitleAr = "الفاء — ف",
                ArabicText = "فَاءٌ",
                Description = "Labiodental Fa: upper teeth on lower lip, its Idghaam and Ikhfaa contexts.",
                DescriptionBn = "ওষ্ঠদন্ত্য ফা: উপরের দাঁত নিচের ঠোঁটে, এর ইদগাম এবং ইখফা প্রসঙ্গ।",
                DescriptionAr = "الفاء الشفوية الأسنانية: الأسنان العليا على الشفة السفلى، وأحكام الإدغام والإخفاء.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 23,
                Title = "Kaf — ك",
                TitleBn = "কাফ — ك",
                TitleAr = "الكاف — ك",
                ArabicText = "كَافٌ",
                Description = "Velar Kaf: back-of-tongue placement, its Idghaam, Ikhfaa, and distinction from Qaf.",
                DescriptionBn = "কোমল তালব্য কাফ: জিহ্বার পিছনের অবস্থান, এর ইদগাম, ইখফা এবং ক্বাফ থেকে পার্থক্য।",
                DescriptionAr = "الكاف اللهوية: وضع مؤخر اللسان، وأحكام الإدغام والإخفاء والتمييز بينها وبين القاف.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 24,
                Title = "Lam — ل",
                TitleBn = "লাম — ل",
                TitleAr = "اللام — ل",
                ArabicText = "لَامٌ",
                Description = "Lateral Lam: side-of-tongue flow, heavy vs light Lam in Allah's name, and Idghaam.",
                DescriptionBn = "পার্শ্বীয় লাম: জিহ্বার পাশ দিয়ে প্রবাহ, আল্লাহ নামে ভারী বনাম হালকা লাম এবং ইদগাম।",
                DescriptionAr = "اللام الجانبية: جريان الهواء من جانب اللسان، وتفخيم لام لفظ الجلالة وترقيقها، والإدغام.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 25,
                Title = "Nun — ن",
                TitleBn = "নুন — ن",
                TitleAr = "النون — ن",
                ArabicText = "نُونٌ",
                Description = "Nasal Nun: Ghunnah rules — Idghaam, Ikhfaa, Iqlaab, and Idhar with all 28 letters.",
                DescriptionBn = "নাসিক্য নুন: গুন্নাহ নিয়মাবলী — ইদগাম, ইখফা, ইক্বলাব এবং সব ২৮টি অক্ষরের সাথে ইযহার।",
                DescriptionAr = "النون الغنية: أحكام الغنة — الإدغام والإخفاء والإقلاب والإظهار مع الحروف الثمانية والعشرين.",
                RewardXp = 25,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 26,
                Title = "Ha — ه",
                TitleBn = "হা — ه",
                TitleAr = "الهاء — ه",
                ArabicText = "هَاءٌ",
                Description = "Light glottal Ha: soft breath sound, Silah rules for Haas in connected recitation.",
                DescriptionBn = "হালকা গলনালীয় হা: মৃদু শ্বাস শব্দ, সংযুক্ত তিলাওয়াতে হা-এর সিলা নিয়মাবলী।",
                DescriptionAr = "الهاء الخفيفة: الصوت النفسي اللطيف، وأحكام الصلة للهاءات في الوصل.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 27,
                Title = "Waw — و",
                TitleBn = "ওয়াও — و",
                TitleAr = "الواو — و",
                ArabicText = "وَاوٌ",
                Description = "Semi-vowel Waw: consonant vs long vowel role, Madd elongation and Idghaam with Meem.",
                DescriptionBn = "অর্ধ-স্বর ওয়াও: ব্যঞ্জন বনাম দীর্ঘ স্বরের ভূমিকা, মাদ্দ দীর্ঘায়িতকরণ এবং মীমের সাথে ইদগাম।",
                DescriptionAr = "الواو شبه الصائت: دورها كصامت وصائت طويل، وأحكام المد والإدغام مع الميم.",
                RewardXp = 20,
                IsPremium = false
            },
            new LearningContent
            {
                Id = 28,
                Title = "Ya — ي",
                TitleBn = "ইয়া — ي",
                TitleAr = "الياء — ي",
                ArabicText = "يَاءٌ",
                Description = "Semi-vowel Ya: consonant vs long vowel role, Madd elongation and Idghaam rules.",
                DescriptionBn = "অর্ধ-স্বর ইয়া: ব্যঞ্জন বনাম দীর্ঘ স্বরের ভূমিকা, মাদ্দ দীর্ঘায়িতকরণ এবং ইদগাম নিয়মাবলী।",
                DescriptionAr = "الياء شبه الصائت: دورها كصامت وصائت طويل، وأحكام المد والإدغام.",
                RewardXp = 20,
                IsPremium = false
            }
        );
    }
}

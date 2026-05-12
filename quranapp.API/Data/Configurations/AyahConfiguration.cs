using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quranapp.API.Entities;

namespace quranapp.API.Data.Configurations;

public sealed class AyahConfiguration : IEntityTypeConfiguration<Ayah>
{
    public void Configure(EntityTypeBuilder<Ayah> builder)
    {
        builder.ToTable("ayah", "quran");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("ayah_id");

        builder.Property(x => x.SurahId)
            .HasColumnName("surah_id")
            .IsRequired();

        builder.Property(x => x.Number)
            .HasColumnName("number")
            .IsRequired();

        builder.Property(x => x.ArabicText)
            .HasColumnName("arabic_text")
            .IsRequired();

        builder.Property(x => x.ArabicHtml)
            .HasColumnName("arabic_html")
            .IsRequired();

        builder.Property(x => x.Translation)
            .HasColumnName("translation")
            .IsRequired();
            
        builder.Property(x => x.TranslationBn)
            .HasColumnName("translation_bn")
            .HasDefaultValue("");

        builder.HasOne(x => x.Surah)
            .WithMany(s => s.Ayahs)
            .HasForeignKey(x => x.SurahId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.SurahId, x.Number }).IsUnique();

        // ── Al-Fatiha (Surah 1) ────────────────────────────────────────────
        builder.HasData(
            new Ayah
            {
                Id = 1, SurahId = 1, Number = 1,
                ArabicText = "بِسۡمِ ٱللَّهِ ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ",
                ArabicHtml  = "<span class=\"tj-madd\">بِسۡمِ ٱللَّهِ ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ</span>",
                Translation  = "In the name of Allah, the Entirely Merciful, the Especially Merciful.",
                TranslationBn = "পরম করুণাময় অসীম দয়ালু আল্লাহর নামে।"
            },
            new Ayah
            {
                Id = 2, SurahId = 1, Number = 2,
                ArabicText = "ٱلۡحَمۡدُ لِلَّهِ رَبِّ ٱلۡعَٰلَمِينَ",
                ArabicHtml  = "ٱلۡحَمۡدُ لِلَّهِ رَبِّ <span class=\"tj-madd\">ٱلۡعَٰلَمِينَ</span>",
                Translation  = "[All] praise is [due] to Allah, Lord of the worlds.",
                TranslationBn = "যাবতীয় প্রশংসা জগতসমূহের প্রতিপালক আল্লাহর জন্য।"
            },
            new Ayah
            {
                Id = 3, SurahId = 1, Number = 3,
                ArabicText = "ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ",
                ArabicHtml  = "<span class=\"tj-ghunna\">ٱلرَّحۡمَٰنِ</span> <span class=\"tj-madd\">ٱلرَّحِيمِ</span>",
                Translation  = "The Entirely Merciful, the Especially Merciful.",
                TranslationBn = "যিনি পরম করুণাময়, অসীম দয়ালু।"
            },
            new Ayah
            {
                Id = 4, SurahId = 1, Number = 4,
                ArabicText = "مَٰلِكِ يَوۡمِ ٱلدِّينِ",
                ArabicHtml  = "<span class=\"tj-madd\">مَٰلِكِ</span> يَوۡمِ <span class=\"tj-ikhfa\">ٱلدِّينِ</span>",
                Translation  = "Sovereign of the Day of Recompense.",
                TranslationBn = "যিনি বিচার দিনের মালিক।"
            },
            new Ayah
            {
                Id = 5, SurahId = 1, Number = 5,
                ArabicText = "إِيَّاكَ نَعۡبُدُ وَإِيَّاكَ نَسۡتَعِينُ",
                ArabicHtml  = "إِيَّاكَ <span class=\"tj-ghunna\">نَعۡبُدُ</span> وَإِيَّاكَ <span class=\"tj-ghunna\">نَسۡتَعِينُ</span>",
                Translation  = "It is You we worship and You we ask for help.",
                TranslationBn = "আমরা কেবল তোমারই ইবাদত করি এবং কেবল তোমারই সাহায্য প্রার্থনা করি।"
            },
            new Ayah
            {
                Id = 6, SurahId = 1, Number = 6,
                ArabicText = "ٱهۡدِنَا ٱلصِّرَٰطَ ٱلۡمُسۡتَقِيمَ",
                ArabicHtml  = "ٱهۡدِنَا <span class=\"tj-madd\">ٱلصِّرَٰطَ</span> <span class=\"tj-ikhfa\">ٱلۡمُسۡتَقِيمَ</span>",
                Translation  = "Guide us to the straight path.",
                TranslationBn = "আমাদেরকে সরল পথ প্রদর্শন করুন।"
            },
            new Ayah
            {
                Id = 7, SurahId = 1, Number = 7,
                ArabicText = "صِرَٰطَ ٱلَّذِينَ أَنۡعَمۡتَ عَلَيۡهِمۡ غَيۡرِ ٱلۡمَغۡضُوبِ عَلَيۡهِمۡ وَلَا ٱلضَّآلِّينَ",
                ArabicHtml  = "صِرَٰطَ ٱلَّذِينَ <span class=\"tj-ghunna\">أَنۡعَمۡتَ</span> عَلَيۡهِمۡ غَيۡرِ <span class=\"tj-idgham\">ٱلۡمَغۡضُوبِ</span> عَلَيۡهِمۡ وَلَا <span class=\"tj-madd\">ٱلضَّآلِّينَ</span>",
                Translation  = "The path of those upon whom You have bestowed favor, not of those who have evoked [Your] anger or of those who are astray.",
                TranslationBn = "তাদের পথ, যাদেরকে আপনি নিয়ামত দান করেছেন; তাদের পথ নয়, যারা গযবপ্রাপ্ত এবং পথভ্রষ্ট।"
            },
            // ── Al-Baqarah (Surah 2) — first 7 ayahs ────────────────────
            new Ayah
            {
                Id = 8, SurahId = 2, Number = 1,
                ArabicText = "الۤمۤ",
                ArabicHtml  = "<span class=\"tj-madd\">الۤمۤ</span>",
                Translation  = "",
                TranslationBn = "আলিফ-লাম-মীম।"
            },
            new Ayah
            {
                Id = 9, SurahId = 2, Number = 2,
                ArabicText = "ذَٰلِكَ ٱلۡكِتَٰبُ لَا رَيۡبَۛ فِيهِۛ هُدًى لِّلۡمُتَّقِينَ",
                ArabicHtml  = "ذَٰلِكَ ٱلۡكِتَٰبُ لَا <span class=\"tj-ghunna\">رَيۡبَۛ</span> فِيهِۛ هُدًى لِّلۡ<span class=\"tj-ikhfa\">مُتَّقِينَ</span>",
                Translation  = "This is the Book about which there is no doubt, a guidance for those conscious of Allah.",
                TranslationBn = "এই সেই কিতাব, যাতে কোন সন্দেহ নেই, মুত্তাকীদের জন্য হিদায়াত।"
            },
            new Ayah
            {
                Id = 10, SurahId = 2, Number = 3,
                ArabicText = "ٱلَّذِينَ يُؤۡمِنُونَ بِٱلۡغَيۡبِ وَيُقِيمُونَ ٱلصَّلَوٰةَ وَمِمَّا رَزَقۡنَٰهُمۡ يُنفِقُونَ",
                ArabicHtml  = "ٱلَّذِينَ يُؤۡمِنُونَ <span class=\"tj-madd\">بِٱلۡغَيۡبِ</span> وَيُقِيمُونَ <span class=\"tj-qalqalah\">ٱلصَّلَوٰةَ</span> وَمِمَّا <span class=\"tj-idgham\">رَزَقۡنَٰهُمۡ</span> يُنفِقُونَ",
                Translation  = "Who believe in the unseen, establish prayer, and spend out of what We have provided for them.",
                TranslationBn = "যারা অদৃশ্যে ঈমান আনে, সালাত কায়েম করে এবং আমি তাদেরকে যে রিযিক দিয়েছি তা থেকে ব্যয় করে।"
            },
            new Ayah
            {
                Id = 11, SurahId = 2, Number = 4,
                ArabicText = "وَٱلَّذِينَ يُؤۡمِنُونَ بِمَآ أُنزِلَ إِلَيۡكَ وَمَآ أُنزِلَ مِن قَبۡلِكَ وَبِٱلۡأٓخِرَةِ هُمۡ يُوقِنُونَ",
                ArabicHtml  = "وَٱلَّذِينَ يُؤۡمِنُونَ بِمَآ أُنزِلَ إِلَيۡكَ وَمَآ أُنزِلَ مِن <span class=\"tj-ghunna\">قَبۡلِكَ</span> وَبِٱلۡأٓخِرَةِ <span class=\"tj-madd\">هُمۡ</span> يُوقِنُونَ",
                Translation  = "And who believe in what has been revealed to you, [O Muhammad], and what was revealed before you, and of the Hereafter they are certain.",
                TranslationBn = "এবং যারা ঈমান আনে আপনার প্রতি যা নাযিল করা হয়েছে এবং আপনার পূর্বে যা নাযিল করা হয়েছে তার প্রতি এবং আখিরাতের প্রতি তারা ইয়াকীন রাখে।"
            },
            new Ayah
            {
                Id = 12, SurahId = 2, Number = 5,
                ArabicText = "أُوْلَٰٓئِكَ عَلَىٰ هُدًى مِّن رَّبِّهِمۡ وَأُوْلَٰٓئِكَ هُمُ ٱلۡمُفۡلِحُونَ",
                ArabicHtml  = "أُوْلَٰٓئِكَ عَلَىٰ <span class=\"tj-madd\">هُدًى</span> مِّن <span class=\"tj-idgham\">رَّبِّهِمۡ</span> وَأُوْلَٰٓئِكَ هُمُ <span class=\"tj-ghunna\">ٱلۡمُفۡلِحُونَ</span>",
                Translation  = "Those are upon [right] guidance from their Lord, and it is those who are the successful.",
                TranslationBn = "তারাই তাদের রবের পক্ষ থেকে হিদায়াতের উপর রয়েছে এবং তারাই সফলকাম।"
            },
            new Ayah
            {
                Id = 13, SurahId = 2, Number = 6,
                ArabicText = "إِنَّ ٱلَّذِينَ كَفَرُواْ سَوَآءٌ عَلَيۡهِمۡ ءَأَنذَرۡتَهُمۡ أَمۡ لَمۡ تُنذِرۡهُمۡ لَا يُؤۡمِنُونَ",
                ArabicHtml  = "إِنَّ ٱلَّذِينَ <span class=\"tj-ikhfa\">كَفَرُواْ</span> سَوَآءٌ عَلَيۡهِمۡ ءَأَنذَرۡتَهُمۡ أَمۡ لَمۡ <span class=\"tj-ghunna\">تُنذِرۡهُمۡ</span> لَا يُؤۡمِنُونَ",
                Translation  = "Indeed, those who disbelieve — it is all the same for them whether you warn them or do not warn them — they will not believe.",
                TranslationBn = "নিশ্চয় যারা কুফরী করেছে, আপনি তাদেরকে সতর্ক করুন বা না করুন, তাদের পক্ষে উভয়ই সমান; তারা ঈমান আনবে না।"
            },
            new Ayah
            {
                Id = 14, SurahId = 2, Number = 7,
                ArabicText = "خَتَمَ ٱللَّهُ عَلَىٰ قُلُوبِهِمۡ وَعَلَىٰ سَمۡعِهِمۡ وَعَلَىٰٓ أَبۡصَٰرِهِمۡ غِشَٰوَةٌ وَلَهُمۡ عَذَابٌ عَظِيمٌ",
                ArabicHtml  = "خَتَمَ ٱللَّهُ عَلَىٰ <span class=\"tj-ikhfa\">قُلُوبِهِمۡ</span> وَعَلَىٰ <span class=\"tj-ghunna\">سَمۡعِهِمۡ</span> وَعَلَىٰٓ أَبۡصَٰرِهِمۡ <span class=\"tj-madd\">غِشَٰوَةٌ</span> وَلَهُمۡ عَذَابٌ عَظِيمٌ",
                Translation  = "Allah has set a seal upon their hearts and upon their hearing, and over their vision is a veil. And for them is a great punishment.",
                TranslationBn = "আল্লাহ তাদের অন্তর ও তাদের কানের উপর মোহর মেরে দিয়েছেন এবং তাদের চোখের উপর রয়েছে আবরণ। আর তাদের জন্য রয়েছে মহা আযাব।"
            }
        );
    }
}

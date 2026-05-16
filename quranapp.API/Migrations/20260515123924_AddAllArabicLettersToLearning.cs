using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAllArabicLettersToLearning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "description_ar", "description_bn", "reward_xp", "title", "title_ar", "title_bn" },
                values: new object[,]
                {
                    { 6, "أَلِفٌ", "The first letter: Alif's role as a carrier of hamza, its Madd elongation, and glottal stop.", "الحرف الأول: دور الألف كحامل للهمزة، ومدها، والوقف الحلقي.", "প্রথম অক্ষর: হামজার বাহক হিসেবে আলিফের ভূমিকা, এর মাদ্দ দীর্ঘায়িতকরণ এবং গলনালীয় থামা।", 15, "Alif — ا", "الألف — ا", "আলিফ — ا" },
                    { 7, "تَاءٌ", "Dental Ta: articulation from the tip of the tongue, its Idghaam and Ikhfaa contexts.", "التاء الأسنانية: المخرج من طرف اللسان، وأحكام الإدغام والإخفاء.", "দন্ত্য তা: জিহ্বার আগা থেকে উচ্চারণ, এর ইদগাম এবং ইখফা প্রসঙ্গ।", 20, "Ta — ت", "التاء — ت", "তা — ت" },
                    { 8, "ثَاءٌ", "Interdental Tha: tongue tip between teeth, its soft sound and Idghaam with Dal and Dhal.", "الثاء بين الأسنانية: طرف اللسان بين الأسنان، وإدغامها مع الدال والذال.", "আন্তদন্ত্য ছা: দাঁতের মধ্যে জিহ্বার আগা, এর মৃদু শব্দ এবং দাল ও ধালের সাথে ইদগাম।", 20, "Tha — ث", "الثاء — ث", "ছা — ث" },
                    { 9, "جِيمٌ", "Palatal Jim: correct middle-tongue placement, its Qalqalah, and Madd rules.", "الجيم الشجرية: الوضع الصحيح لوسط اللسان، وقلقلتها، وأحكام المد.", "তালব্য জিম: সঠিক মধ্য-জিহ্বা অবস্থান, এর কলকলাহ এবং মাদ্দ নিয়মাবলী।", 20, "Jim — ج", "الجيم — ج", "জিম — ج" }
                });

            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "description_ar", "description_bn", "is_premium", "reward_xp", "title", "title_ar", "title_bn" },
                values: new object[] { 10, "حَاءٌ", "Pharyngeal Ha: gentle throat constriction, distinction from Haa (ه) and Kha (خ).", "الحاء الحلقية: الانقباض اللطيف للحلق، والتمييز بينها وبين الهاء والخاء.", "গলনালীয় হা: মৃদু গলনালী সংকোচন, হা (ه) এবং খা (خ) থেকে পার্থক্য।", true, 25, "Ha — ح", "الحاء — ح", "হা — ح" });

            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "description_ar", "description_bn", "reward_xp", "title", "title_ar", "title_bn" },
                values: new object[,]
                {
                    { 11, "دَالٌ", "Dental Dal: strong tip-of-tongue contact, its Qalqalah and Idghaam rules.", "الدال الأسنانية: الاعتماد القوي لطرف اللسان، وأحكام القلقلة والإدغام.", "দন্ত্য দাল: শক্তিশালী জিহ্বার আগার স্পর্শ, এর কলকলাহ এবং ইদগাম নিয়মাবলী।", 20, "Dal — د", "الدال — د", "দাল — د" },
                    { 12, "ذَالٌ", "Interdental Dhal: voiced counterpart of Tha, its Idghaam and usage in Quran.", "الذال بين الأسنانية: المرادف المجهور للثاء، وإدغامها واستخدامها في القرآن.", "আন্তদন্ত্য যাল: ছার কণ্ঠধ্বনিযুক্ত প্রতিরূপ, এর ইদগাম এবং কুরআনে ব্যবহার।", 20, "Dhal — ذ", "الذال — ذ", "যাল — ذ" },
                    { 13, "رَاءٌ", "Trill Ra: heavy and light forms (Tafkheem/Tarqeeq), its conditions and Madd elongation.", "الراء المكررة: التفخيم والترقيق وشروطهما، وأحكام المد.", "কম্পনশীল রা: ভারী ও হালকা রূপ (তাফখিম/তারক্বিক), এর শর্তাবলী এবং মাদ্দ দীর্ঘায়িতকরণ।", 25, "Ra — ر", "الراء — ر", "রা — ر" },
                    { 14, "زَايٌ", "Sibilant Zay: voiced S-sound, its Idghaam rules and pronunciation precision.", "الزاي الصفيرية: السين المجهورة، وأحكام الإدغام ودقة النطق.", "শিসধ্বনিযুক্ত যায়: কণ্ঠধ্বনিযুক্ত স-শব্দ, এর ইদগাম নিয়মাবলী এবং উচ্চারণ সূক্ষ্মতা।", 20, "Zay — ز", "الزاي — ز", "যায় — ز" },
                    { 15, "سِينٌ", "Sibilant Sin: clean S-sound without hissing, Ikhfaa positions and Idghaam.", "السين الصفيرية: صوت السين النقي بلا صفير، ومواضع الإخفاء والإدغام.", "শিসধ্বনিযুক্ত সিন: শিসবিহীন পরিষ্কার স-শব্দ, ইখফা অবস্থান এবং ইদগাম।", 20, "Sin — س", "السين — س", "সিন — س" },
                    { 16, "شِينٌ", "Shin: palatal Sh-sound, its spreading quality (Tafashy), and Idghaam rules.", "الشين: صوت الشين الشجري، وصفة التفشي، وأحكام الإدغام.", "শিন: তালব্য শ-শব্দ, এর বিস্তার গুণ (তাফাশি) এবং ইদগাম নিয়মাবলী।", 20, "Shin — ش", "الشين — ش", "শিন — ش" }
                });

            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "description_ar", "description_bn", "is_premium", "reward_xp", "title", "title_ar", "title_bn" },
                values: new object[,]
                {
                    { 17, "صَادٌ", "Emphatic Sad: heavy pharyngealized S, its Tafkheem and distinction from Sin.", "الصاد المطبق: السين المفخمة، وتفخيمها، والتمييز بينها وبين السين.", "জোরালো সোয়াদ: ভারী গলনালীয় স, এর তাফখিম এবং সিন থেকে পার্থক্য।", true, 25, "Sad — ص", "الصاد — ص", "সোয়াদ — ص" },
                    { 18, "ضَادٌ", "The unique Dad: exclusive to Arabic, correct lateral articulation and Tafkheem.", "الضاد الفريدة: خصيصة للعربية، المخرج الجانبي الصحيح والتفخيم.", "অনন্য দোয়াদ: আরবিতে বিশেষ, সঠিক পার্শ্বীয় উচ্চারণ এবং তাফখিম।", true, 30, "Dad — ض", "الضاد — ض", "দোয়াদ — ض" },
                    { 19, "طَاءٌ", "Emphatic Taa: heavy pharyngealized T, its Tafkheem, Qalqalah, and Idghaam.", "الطاء المطبق: التاء المفخمة، وتفخيمها وقلقلتها وإدغامها.", "জোরালো তোয়া: ভারী গলনালীয় ট, এর তাফখিম, কলকলাহ এবং ইদগাম।", true, 30, "Taa — ط", "الطاء — ط", "তোয়া — ط" },
                    { 20, "ظَاءٌ", "Emphatic Dha: pharyngealized interdental, correct heavy pronunciation and Ikhfaa.", "الظاء المطبق: بين الأسنانية المفخمة، والنطق الصحيح الثقيل والإخفاء.", "জোরালো যোয়া: গলনালীয় আন্তদন্ত্য, সঠিক ভারী উচ্চারণ এবং ইখফা।", true, 30, "Dha — ظ", "الظاء — ظ", "যোয়া — ظ" },
                    { 21, "غَيْنٌ", "Velar Ghain: voiced counterpart of Kha, its Tafkheem properties and Madd.", "الغين اللهوية: المرادف المجهور للخاء، وخصائص التفخيم والمد.", "কোমল তালব্য গাইন: খার কণ্ঠধ্বনিযুক্ত প্রতিরূপ, এর তাফখিম গুণাবলী এবং মাদ্দ।", true, 25, "Ghain — غ", "الغين — غ", "গাইন — غ" }
                });

            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "description_ar", "description_bn", "reward_xp", "title", "title_ar", "title_bn" },
                values: new object[,]
                {
                    { 22, "فَاءٌ", "Labiodental Fa: upper teeth on lower lip, its Idghaam and Ikhfaa contexts.", "الفاء الشفوية الأسنانية: الأسنان العليا على الشفة السفلى، وأحكام الإدغام والإخفاء.", "ওষ্ঠদন্ত্য ফা: উপরের দাঁত নিচের ঠোঁটে, এর ইদগাম এবং ইখফা প্রসঙ্গ।", 20, "Fa — ف", "الفاء — ف", "ফা — ف" },
                    { 23, "كَافٌ", "Velar Kaf: back-of-tongue placement, its Idghaam, Ikhfaa, and distinction from Qaf.", "الكاف اللهوية: وضع مؤخر اللسان، وأحكام الإدغام والإخفاء والتمييز بينها وبين القاف.", "কোমল তালব্য কাফ: জিহ্বার পিছনের অবস্থান, এর ইদগাম, ইখফা এবং ক্বাফ থেকে পার্থক্য।", 20, "Kaf — ك", "الكاف — ك", "কাফ — ك" },
                    { 24, "لَامٌ", "Lateral Lam: side-of-tongue flow, heavy vs light Lam in Allah's name, and Idghaam.", "اللام الجانبية: جريان الهواء من جانب اللسان، وتفخيم لام لفظ الجلالة وترقيقها، والإدغام.", "পার্শ্বীয় লাম: জিহ্বার পাশ দিয়ে প্রবাহ, আল্লাহ নামে ভারী বনাম হালকা লাম এবং ইদগাম।", 20, "Lam — ل", "اللام — ل", "লাম — ل" },
                    { 25, "نُونٌ", "Nasal Nun: Ghunnah rules — Idghaam, Ikhfaa, Iqlaab, and Idhar with all 28 letters.", "النون الغنية: أحكام الغنة — الإدغام والإخفاء والإقلاب والإظهار مع الحروف الثمانية والعشرين.", "নাসিক্য নুন: গুন্নাহ নিয়মাবলী — ইদগাম, ইখফা, ইক্বলাব এবং সব ২৮টি অক্ষরের সাথে ইযহার।", 25, "Nun — ن", "النون — ن", "নুন — ن" },
                    { 26, "هَاءٌ", "Light glottal Ha: soft breath sound, Silah rules for Haas in connected recitation.", "الهاء الخفيفة: الصوت النفسي اللطيف، وأحكام الصلة للهاءات في الوصل.", "হালকা গলনালীয় হা: মৃদু শ্বাস শব্দ, সংযুক্ত তিলাওয়াতে হা-এর সিলা নিয়মাবলী।", 20, "Ha — ه", "الهاء — ه", "হা — ه" },
                    { 27, "وَاوٌ", "Semi-vowel Waw: consonant vs long vowel role, Madd elongation and Idghaam with Meem.", "الواو شبه الصائت: دورها كصامت وصائت طويل، وأحكام المد والإدغام مع الميم.", "অর্ধ-স্বর ওয়াও: ব্যঞ্জন বনাম দীর্ঘ স্বরের ভূমিকা, মাদ্দ দীর্ঘায়িতকরণ এবং মীমের সাথে ইদগাম।", 20, "Waw — و", "الواو — و", "ওয়াও — و" },
                    { 28, "يَاءٌ", "Semi-vowel Ya: consonant vs long vowel role, Madd elongation and Idghaam rules.", "الياء شبه الصائت: دورها كصامت وصائت طويل، وأحكام المد والإدغام.", "অর্ধ-স্বর ইয়া: ব্যঞ্জন বনাম দীর্ঘ স্বরের ভূমিকা, মাদ্দ দীর্ঘায়িতকরণ এবং ইদগাম নিয়মাবলী।", 20, "Ya — ي", "الياء — ي", "ইয়া — ي" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 28);
        }
    }
}

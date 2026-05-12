using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalizedContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "name_translation_bn",
                schema: "quran",
                table: "surah",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "description_ar",
                schema: "learning",
                table: "learning_content",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "description_bn",
                schema: "learning",
                table: "learning_content",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title_ar",
                schema: "learning",
                table: "learning_content",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title_bn",
                schema: "learning",
                table: "learning_content",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "translation_bn",
                schema: "quran",
                table: "ayah",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 1,
                column: "translation_bn",
                value: "পরম করুণাময় অসীম দয়ালু আল্লাহর নামে।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 2,
                column: "translation_bn",
                value: "যাবতীয় প্রশংসা জগতসমূহের প্রতিপালক আল্লাহর জন্য।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 3,
                column: "translation_bn",
                value: "যিনি পরম করুণাময়, অসীম দয়ালু।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 4,
                column: "translation_bn",
                value: "যিনি বিচার দিনের মালিক।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 5,
                column: "translation_bn",
                value: "আমরা কেবল তোমারই ইবাদত করি এবং কেবল তোমারই সাহায্য প্রার্থনা করি।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 6,
                column: "translation_bn",
                value: "আমাদেরকে সরল পথ প্রদর্শন করুন।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 7,
                column: "translation_bn",
                value: "তাদের পথ, যাদেরকে আপনি নিয়ামত দান করেছেন; তাদের পথ নয়, যারা গযবপ্রাপ্ত এবং পথভ্রষ্ট।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 8,
                column: "translation_bn",
                value: "আলিফ-লাম-মীম।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 9,
                column: "translation_bn",
                value: "এই সেই কিতাব, যাতে কোন সন্দেহ নেই, মুত্তাকীদের জন্য হিদায়াত।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 10,
                column: "translation_bn",
                value: "যারা অদৃশ্যে ঈমান আনে, সালাত কায়েম করে এবং আমি তাদেরকে যে রিযিক দিয়েছি তা থেকে ব্যয় করে।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 11,
                column: "translation_bn",
                value: "এবং যারা ঈমান আনে আপনার প্রতি যা নাযিল করা হয়েছে এবং আপনার পূর্বে যা নাযিল করা হয়েছে তার প্রতি এবং আখিরাতের প্রতি তারা ইয়াকীন রাখে।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 12,
                column: "translation_bn",
                value: "তারাই তাদের রবের পক্ষ থেকে হিদায়াতের উপর রয়েছে এবং তারাই সফলকাম।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 13,
                column: "translation_bn",
                value: "নিশ্চয় যারা কুফরী করেছে, আপনি তাদেরকে সতর্ক করুন বা না করুন, তাদের পক্ষে উভয়ই সমান; তারা ঈমান আনবে না।");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "ayah",
                keyColumn: "ayah_id",
                keyValue: 14,
                column: "translation_bn",
                value: "আল্লাহ তাদের অন্তর ও তাদের কানের উপর মোহর মেরে দিয়েছেন এবং তাদের চোখের উপর রয়েছে আবরণ। আর তাদের জন্য রয়েছে মহা আযাব।");

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 1,
                columns: new[] { "description_ar", "description_bn", "title_ar", "title_bn" },
                values: new object[] { "إتقان حرف الباء: مخرج الحرف، الغنة الأساسية، وأحكام القلقلة.", "বা অক্ষরটি আয়ত্ত করুন: এর উচ্চারণের স্থান, প্রয়োজনীয় গুন্নাহ এবং কলকলাহ নিয়মাবলী।", "الباء — ب", "বা — ب" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 2,
                columns: new[] { "description_ar", "description_bn", "title_ar", "title_bn" },
                values: new object[] { "دراسة صدى الميم، الإدغام الشفوي، والإخفاء الشفوي.", "মীমের নাসিক্য অনুরণন, ইদগাম শাফাওয়ী এবং ইখফা শাফাওয়ী অধ্যয়ন করুন।", "الميم — م", "মীম — م" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 3,
                columns: new[] { "description_ar", "description_bn", "title_ar", "title_bn" },
                values: new object[] { "القاف العميقة: قلقلتها، أحكام المد، والتمييز بينها وبين الكاف.", "গভীর কন্ঠনালীর ক্বাফ: এর কলকলাহ, দীর্ঘায়িত করার নিয়ম এবং কাফ থেকে পার্থক্য।", "القاف — ق", "ক্বাফ — ق" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 4,
                columns: new[] { "description_ar", "description_bn", "title_ar", "title_bn" },
                values: new object[] { "العين الحلقية: الانقباض الصحيح، صفات الحروف المتحركة، وأخطاء التلاوة الشائعة.", "গলনালীর আইন: সঠিক সংকোচন, স্বরবর্ণের গুণাবলী এবং সাধারণ তিলাওয়াতের ভুল।", "العين — ع", "আইন — ع" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 5,
                columns: new[] { "description_ar", "description_bn", "title_ar", "title_bn" },
                values: new object[] { "الخاء اللهوية: صفتها الاحتكاكية المميزة وتطبيقها في تلاوة القرآن.", "কোমল তালব্যের খা: এর স্বতন্ত্র ঘর্ষণজনিত গুণ এবং কুরআন তিলাওয়াতে এর প্রয়োগ।", "الخاء — خ", "খা — خ" });

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 1,
                column: "name_translation_bn",
                value: "সূচনা");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 2,
                column: "name_translation_bn",
                value: "গাভী");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 3,
                column: "name_translation_bn",
                value: "ইমরানের পরিবার");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 4,
                column: "name_translation_bn",
                value: "নারী");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 5,
                column: "name_translation_bn",
                value: "খাদ্য পরিবেশিত টেবিল");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 6,
                column: "name_translation_bn",
                value: "গবাদি পশু");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 7,
                column: "name_translation_bn",
                value: "উঁচু স্থান");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 8,
                column: "name_translation_bn",
                value: "যুদ্ধলব্ধ সম্পদ");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 9,
                column: "name_translation_bn",
                value: "তওবা");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 10,
                column: "name_translation_bn",
                value: "ইউনুস");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 11,
                column: "name_translation_bn",
                value: "হুদ");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 12,
                column: "name_translation_bn",
                value: "ইউসুফ");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 36,
                column: "name_translation_bn",
                value: "ইয়াসীন");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 67,
                column: "name_translation_bn",
                value: "রাজত্ব");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 112,
                column: "name_translation_bn",
                value: "একনিষ্ঠতা");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 113,
                column: "name_translation_bn",
                value: "ঊষা");

            migrationBuilder.UpdateData(
                schema: "quran",
                table: "surah",
                keyColumn: "surah_id",
                keyValue: 114,
                column: "name_translation_bn",
                value: "মানবজাতি");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "name_translation_bn",
                schema: "quran",
                table: "surah");

            migrationBuilder.DropColumn(
                name: "description_ar",
                schema: "learning",
                table: "learning_content");

            migrationBuilder.DropColumn(
                name: "description_bn",
                schema: "learning",
                table: "learning_content");

            migrationBuilder.DropColumn(
                name: "title_ar",
                schema: "learning",
                table: "learning_content");

            migrationBuilder.DropColumn(
                name: "title_bn",
                schema: "learning",
                table: "learning_content");

            migrationBuilder.DropColumn(
                name: "translation_bn",
                schema: "quran",
                table: "ayah");
        }
    }
}

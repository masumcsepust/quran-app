using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddQuranAndLessonTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "quran");

            migrationBuilder.AddColumn<bool>(
                name: "is_premium",
                schema: "learning",
                table: "learning_content",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "lesson_completion",
                schema: "learning",
                columns: table => new
                {
                    lesson_completion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    content_id = table.Column<int>(type: "integer", nullable: false),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_completion", x => x.lesson_completion_id);
                });

            migrationBuilder.CreateTable(
                name: "surah",
                schema: "quran",
                columns: table => new
                {
                    surah_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<int>(type: "integer", nullable: false),
                    arabic_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name_transliterated = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name_translation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    total_ayahs = table.Column<int>(type: "integer", nullable: false),
                    revelation_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    juz_number = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_surah", x => x.surah_id);
                });

            migrationBuilder.CreateTable(
                name: "ayah",
                schema: "quran",
                columns: table => new
                {
                    ayah_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    surah_id = table.Column<int>(type: "integer", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    arabic_text = table.Column<string>(type: "text", nullable: false),
                    arabic_html = table.Column<string>(type: "text", nullable: false),
                    translation = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ayah", x => x.ayah_id);
                    table.ForeignKey(
                        name: "FK_ayah_surah_surah_id",
                        column: x => x.surah_id,
                        principalSchema: "quran",
                        principalTable: "surah",
                        principalColumn: "surah_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 1,
                columns: new[] { "arabic_text", "description", "title" },
                values: new object[] { "بَاءٌ", "Master the letter Ba: its articulation point, essential Ghunnah, and Qalqalah rules in context.", "Ba — ب" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 2,
                columns: new[] { "arabic_text", "description", "title" },
                values: new object[] { "مِيمٌ", "Study Meem's nasal resonance, Idghaam Shafawi, and Ikhfaa Shafawi with Waw.", "Meem — م" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 3,
                columns: new[] { "arabic_text", "description", "is_premium", "reward_xp", "title" },
                values: new object[] { "قَافٌ", "Deep throat Qaf: its Qalqalah, elongation rules, and distinction from Kaf.", true, 30, "Qaf — ق" });

            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "is_premium", "reward_xp", "title" },
                values: new object[,]
                {
                    { 4, "عَيْنٌ", "Pharyngeal Ain: correct constriction, vowel qualities, and common recitation mistakes.", true, 30, "Ain — ع" },
                    { 5, "خَاءٌ", "Velar Kha: its distinctive fricative quality and application in Quran recitation.", true, 30, "Kha — خ" }
                });

            migrationBuilder.InsertData(
                schema: "quran",
                table: "surah",
                columns: new[] { "surah_id", "arabic_name", "juz_number", "name_translation", "name_transliterated", "number", "revelation_type", "total_ayahs" },
                values: new object[,]
                {
                    { 1, "الفاتحة", 1, "The Opening", "Al-Fatiha", 1, "Meccan", 7 },
                    { 2, "البقرة", 1, "The Cow", "Al-Baqarah", 2, "Medinan", 286 },
                    { 3, "آل عمران", 3, "Family of Imran", "Ali 'Imran", 3, "Medinan", 200 },
                    { 4, "النساء", 4, "The Women", "An-Nisa", 4, "Medinan", 176 },
                    { 5, "المائدة", 6, "The Table Spread", "Al-Ma'idah", 5, "Medinan", 120 },
                    { 6, "الأنعام", 7, "The Cattle", "Al-An'am", 6, "Meccan", 165 },
                    { 7, "الأعراف", 8, "The Heights", "Al-A'raf", 7, "Meccan", 206 },
                    { 8, "الأنفال", 9, "The Spoils of War", "Al-Anfal", 8, "Medinan", 75 },
                    { 9, "التوبة", 10, "The Repentance", "At-Tawbah", 9, "Medinan", 129 },
                    { 10, "يونس", 11, "Jonah", "Yunus", 10, "Meccan", 109 },
                    { 11, "هود", 11, "Hud", "Hud", 11, "Meccan", 123 },
                    { 12, "يوسف", 12, "Joseph", "Yusuf", 12, "Meccan", 111 },
                    { 36, "يس", 22, "Ya Sin", "Ya-Sin", 36, "Meccan", 83 },
                    { 67, "الملك", 29, "The Sovereignty", "Al-Mulk", 67, "Meccan", 30 },
                    { 112, "الإخلاص", 30, "Sincerity", "Al-Ikhlas", 112, "Meccan", 4 },
                    { 113, "الفلق", 30, "The Daybreak", "Al-Falaq", 113, "Meccan", 5 },
                    { 114, "الناس", 30, "Mankind", "An-Nas", 114, "Meccan", 6 }
                });

            migrationBuilder.InsertData(
                schema: "quran",
                table: "ayah",
                columns: new[] { "ayah_id", "arabic_html", "arabic_text", "number", "surah_id", "translation" },
                values: new object[,]
                {
                    { 1, "<span class=\"tj-madd\">بِسۡمِ ٱللَّهِ ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ</span>", "بِسۡمِ ٱللَّهِ ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ", 1, 1, "In the name of Allah, the Entirely Merciful, the Especially Merciful." },
                    { 2, "ٱلۡحَمۡدُ لِلَّهِ رَبِّ <span class=\"tj-madd\">ٱلۡعَٰلَمِينَ</span>", "ٱلۡحَمۡدُ لِلَّهِ رَبِّ ٱلۡعَٰلَمِينَ", 2, 1, "[All] praise is [due] to Allah, Lord of the worlds." },
                    { 3, "<span class=\"tj-ghunna\">ٱلرَّحۡمَٰنِ</span> <span class=\"tj-madd\">ٱلرَّحِيمِ</span>", "ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ", 3, 1, "The Entirely Merciful, the Especially Merciful." },
                    { 4, "<span class=\"tj-madd\">مَٰلِكِ</span> يَوۡمِ <span class=\"tj-ikhfa\">ٱلدِّينِ</span>", "مَٰلِكِ يَوۡمِ ٱلدِّينِ", 4, 1, "Sovereign of the Day of Recompense." },
                    { 5, "إِيَّاكَ <span class=\"tj-ghunna\">نَعۡبُدُ</span> وَإِيَّاكَ <span class=\"tj-ghunna\">نَسۡتَعِينُ</span>", "إِيَّاكَ نَعۡبُدُ وَإِيَّاكَ نَسۡتَعِينُ", 5, 1, "It is You we worship and You we ask for help." },
                    { 6, "ٱهۡدِنَا <span class=\"tj-madd\">ٱلصِّرَٰطَ</span> <span class=\"tj-ikhfa\">ٱلۡمُسۡتَقِيمَ</span>", "ٱهۡدِنَا ٱلصِّرَٰطَ ٱلۡمُسۡتَقِيمَ", 6, 1, "Guide us to the straight path." },
                    { 7, "صِرَٰطَ ٱلَّذِينَ <span class=\"tj-ghunna\">أَنۡعَمۡتَ</span> عَلَيۡهِمۡ غَيۡرِ <span class=\"tj-idgham\">ٱلۡمَغۡضُوبِ</span> عَلَيۡهِمۡ وَلَا <span class=\"tj-madd\">ٱلضَّآلِّينَ</span>", "صِرَٰطَ ٱلَّذِينَ أَنۡعَمۡتَ عَلَيۡهِمۡ غَيۡرِ ٱلۡمَغۡضُوبِ عَلَيۡهِمۡ وَلَا ٱلضَّآلِّينَ", 7, 1, "The path of those upon whom You have bestowed favor, not of those who have evoked [Your] anger or of those who are astray." },
                    { 8, "<span class=\"tj-madd\">الۤمۤ</span>", "الۤمۤ", 1, 2, "" },
                    { 9, "ذَٰلِكَ ٱلۡكِتَٰبُ لَا <span class=\"tj-ghunna\">رَيۡبَۛ</span> فِيهِۛ هُدًى لِّلۡ<span class=\"tj-ikhfa\">مُتَّقِينَ</span>", "ذَٰلِكَ ٱلۡكِتَٰبُ لَا رَيۡبَۛ فِيهِۛ هُدًى لِّلۡمُتَّقِينَ", 2, 2, "This is the Book about which there is no doubt, a guidance for those conscious of Allah." },
                    { 10, "ٱلَّذِينَ يُؤۡمِنُونَ <span class=\"tj-madd\">بِٱلۡغَيۡبِ</span> وَيُقِيمُونَ <span class=\"tj-qalqalah\">ٱلصَّلَوٰةَ</span> وَمِمَّا <span class=\"tj-idgham\">رَزَقۡنَٰهُمۡ</span> يُنفِقُونَ", "ٱلَّذِينَ يُؤۡمِنُونَ بِٱلۡغَيۡبِ وَيُقِيمُونَ ٱلصَّلَوٰةَ وَمِمَّا رَزَقۡنَٰهُمۡ يُنفِقُونَ", 3, 2, "Who believe in the unseen, establish prayer, and spend out of what We have provided for them." },
                    { 11, "وَٱلَّذِينَ يُؤۡمِنُونَ بِمَآ أُنزِلَ إِلَيۡكَ وَمَآ أُنزِلَ مِن <span class=\"tj-ghunna\">قَبۡلِكَ</span> وَبِٱلۡأٓخِرَةِ <span class=\"tj-madd\">هُمۡ</span> يُوقِنُونَ", "وَٱلَّذِينَ يُؤۡمِنُونَ بِمَآ أُنزِلَ إِلَيۡكَ وَمَآ أُنزِلَ مِن قَبۡلِكَ وَبِٱلۡأٓخِرَةِ هُمۡ يُوقِنُونَ", 4, 2, "And who believe in what has been revealed to you, [O Muhammad], and what was revealed before you, and of the Hereafter they are certain." },
                    { 12, "أُوْلَٰٓئِكَ عَلَىٰ <span class=\"tj-madd\">هُدًى</span> مِّن <span class=\"tj-idgham\">رَّبِّهِمۡ</span> وَأُوْلَٰٓئِكَ هُمُ <span class=\"tj-ghunna\">ٱلۡمُفۡلِحُونَ</span>", "أُوْلَٰٓئِكَ عَلَىٰ هُدًى مِّن رَّبِّهِمۡ وَأُوْلَٰٓئِكَ هُمُ ٱلۡمُفۡلِحُونَ", 5, 2, "Those are upon [right] guidance from their Lord, and it is those who are the successful." },
                    { 13, "إِنَّ ٱلَّذِينَ <span class=\"tj-ikhfa\">كَفَرُواْ</span> سَوَآءٌ عَلَيۡهِمۡ ءَأَنذَرۡتَهُمۡ أَمۡ لَمۡ <span class=\"tj-ghunna\">تُنذِرۡهُمۡ</span> لَا يُؤۡمِنُونَ", "إِنَّ ٱلَّذِينَ كَفَرُواْ سَوَآءٌ عَلَيۡهِمۡ ءَأَنذَرۡتَهُمۡ أَمۡ لَمۡ تُنذِرۡهُمۡ لَا يُؤۡمِنُونَ", 6, 2, "Indeed, those who disbelieve — it is all the same for them whether you warn them or do not warn them — they will not believe." },
                    { 14, "خَتَمَ ٱللَّهُ عَلَىٰ <span class=\"tj-ikhfa\">قُلُوبِهِمۡ</span> وَعَلَىٰ <span class=\"tj-ghunna\">سَمۡعِهِمۡ</span> وَعَلَىٰٓ أَبۡصَٰرِهِمۡ <span class=\"tj-madd\">غِشَٰوَةٌ</span> وَلَهُمۡ عَذَابٌ عَظِيمٌ", "خَتَمَ ٱللَّهُ عَلَىٰ قُلُوبِهِمۡ وَعَلَىٰ سَمۡعِهِمۡ وَعَلَىٰٓ أَبۡصَٰرِهِمۡ غِشَٰوَةٌ وَلَهُمۡ عَذَابٌ عَظِيمٌ", 7, 2, "Allah has set a seal upon their hearts and upon their hearing, and over their vision is a veil. And for them is a great punishment." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ayah_surah_id_number",
                schema: "quran",
                table: "ayah",
                columns: new[] { "surah_id", "number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lesson_completion_user_id_content_id",
                schema: "learning",
                table: "lesson_completion",
                columns: new[] { "user_id", "content_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_surah_number",
                schema: "quran",
                table: "surah",
                column: "number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ayah",
                schema: "quran");

            migrationBuilder.DropTable(
                name: "lesson_completion",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "surah",
                schema: "quran");

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "is_premium",
                schema: "learning",
                table: "learning_content");

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 1,
                columns: new[] { "arabic_text", "description", "title" },
                values: new object[] { "بِسْمِ اللّٰهِ الرَّحْمٰنِ الرَّحِيْمِ", "Learn the foundational rules of Tajweed and why reciting the Quran correctly is a religious obligation.", "Introduction to Tajweed" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 2,
                columns: new[] { "arabic_text", "description", "title" },
                values: new object[] { "مَخَارِجُ الْحُرُوفِ", "Study the precise articulation points of each Arabic letter to perfect your pronunciation.", "Makharij al-Huruf" });

            migrationBuilder.UpdateData(
                schema: "learning",
                table: "learning_content",
                keyColumn: "learning_content_id",
                keyValue: 3,
                columns: new[] { "arabic_text", "description", "reward_xp", "title" },
                values: new object[] { "أَحْكَامُ النُّونِ السَّاكِنَةِ وَالتَّنْوِينِ", "Master the four rules governing Noon Sakin and Tanween: Idhaar, Idghaam, Iqlaab, and Ikhfaa.", 20, "Rules of Noon Sakin" });
        }
    }
}

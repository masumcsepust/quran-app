using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddLearningAndProgressTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total_xp",
                schema: "learning",
                table: "user_progress");

            migrationBuilder.CreateTable(
                name: "learning_content",
                schema: "learning",
                columns: table => new
                {
                    learning_content_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    arabic_text = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    reward_xp = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_content", x => x.learning_content_id);
                });

            migrationBuilder.CreateTable(
                name: "progress_track",
                schema: "learning",
                columns: table => new
                {
                    progress_track_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    total_xp = table.Column<int>(type: "integer", nullable: false),
                    completed_lessons_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_progress_track", x => x.progress_track_id);
                    table.ForeignKey(
                        name: "fk_progress_track_user",
                        column: x => x.user_id,
                        principalSchema: "auth",
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "learning",
                table: "learning_content",
                columns: new[] { "learning_content_id", "arabic_text", "description", "reward_xp", "title" },
                values: new object[,]
                {
                    { 1, "بِسْمِ اللّٰهِ الرَّحْمٰنِ الرَّحِيْمِ", "Learn the foundational rules of Tajweed and why reciting the Quran correctly is a religious obligation.", 20, "Introduction to Tajweed" },
                    { 2, "مَخَارِجُ الْحُرُوفِ", "Study the precise articulation points of each Arabic letter to perfect your pronunciation.", 20, "Makharij al-Huruf" },
                    { 3, "أَحْكَامُ النُّونِ السَّاكِنَةِ وَالتَّنْوِينِ", "Master the four rules governing Noon Sakin and Tanween: Idhaar, Idghaam, Iqlaab, and Ikhfaa.", 20, "Rules of Noon Sakin" }
                });

            migrationBuilder.CreateIndex(
                name: "ux_progress_track_user_id",
                schema: "learning",
                table: "progress_track",
                column: "user_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "learning_content",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "progress_track",
                schema: "learning");

            migrationBuilder.AddColumn<int>(
                name: "total_xp",
                schema: "learning",
                table: "user_progress",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}

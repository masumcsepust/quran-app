using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddArabicLetterPronunciation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "pronunciation");

            migrationBuilder.CreateTable(
                name: "arabic_letters",
                schema: "pronunciation",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    letter_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    arabic_char = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    audio_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    viseme_timeline = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_arabic_letters", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "pronunciation",
                table: "arabic_letters",
                columns: new[] { "id", "arabic_char", "audio_url", "letter_name", "viseme_timeline" },
                values: new object[,]
                {
                    { 1, "ا", "/assets/audio/alif.mp3", "Alif", "[\n  {\"start\":0.00,\"end\":0.30,\"mouth\":\"idle\"},\n  {\"start\":0.30,\"end\":0.65,\"mouth\":\"open\"},\n  {\"start\":0.65,\"end\":1.20,\"mouth\":\"wide_aa\"},\n  {\"start\":1.20,\"end\":1.55,\"mouth\":\"open\"},\n  {\"start\":1.55,\"end\":2.00,\"mouth\":\"idle\"}\n]" },
                    { 2, "ب", "/assets/audio/ba.mp3", "Ba", "[\n  {\"start\":0.00,\"end\":0.20,\"mouth\":\"idle\"},\n  {\"start\":0.20,\"end\":0.40,\"mouth\":\"round\"},\n  {\"start\":0.40,\"end\":0.80,\"mouth\":\"open\"},\n  {\"start\":0.80,\"end\":1.10,\"mouth\":\"open\"},\n  {\"start\":1.10,\"end\":1.50,\"mouth\":\"idle\"}\n]" },
                    { 3, "م", "/assets/audio/meem.mp3", "Meem", "[\n  {\"start\":0.00,\"end\":0.20,\"mouth\":\"idle\"},\n  {\"start\":0.20,\"end\":0.55,\"mouth\":\"round\"},\n  {\"start\":0.55,\"end\":0.90,\"mouth\":\"idle\"},\n  {\"start\":0.90,\"end\":1.20,\"mouth\":\"open\"},\n  {\"start\":1.20,\"end\":1.60,\"mouth\":\"idle\"}\n]" },
                    { 4, "ن", "/assets/audio/nun.mp3", "Nun", "[\n  {\"start\":0.00,\"end\":0.20,\"mouth\":\"idle\"},\n  {\"start\":0.20,\"end\":0.50,\"mouth\":\"open\"},\n  {\"start\":0.50,\"end\":0.85,\"mouth\":\"wide_aa\"},\n  {\"start\":0.85,\"end\":1.20,\"mouth\":\"idle\"}\n]" },
                    { 5, "ف", "/assets/audio/fa.mp3", "Fa", "[\n  {\"start\":0.00,\"end\":0.20,\"mouth\":\"idle\"},\n  {\"start\":0.20,\"end\":0.45,\"mouth\":\"bite\"},\n  {\"start\":0.45,\"end\":0.80,\"mouth\":\"open\"},\n  {\"start\":0.80,\"end\":1.20,\"mouth\":\"idle\"}\n]" },
                    { 6, "و", "/assets/audio/waw.mp3", "Waw", "[\n  {\"start\":0.00,\"end\":0.20,\"mouth\":\"idle\"},\n  {\"start\":0.20,\"end\":0.55,\"mouth\":\"round\"},\n  {\"start\":0.55,\"end\":0.90,\"mouth\":\"round\"},\n  {\"start\":0.90,\"end\":1.30,\"mouth\":\"open\"},\n  {\"start\":1.30,\"end\":1.70,\"mouth\":\"idle\"}\n]" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "arabic_letters",
                schema: "pronunciation");
        }
    }
}

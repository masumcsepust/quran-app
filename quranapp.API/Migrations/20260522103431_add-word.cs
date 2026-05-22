using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class addword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "word",
                schema: "quran",
                columns: table => new
                {
                    word_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    verse_id = table.Column<int>(type: "integer", nullable: false),
                    word_ordered = table.Column<int>(type: "integer", nullable: false),
                    text_ar = table.Column<string>(type: "text", nullable: false),
                    text_bn = table.Column<string>(type: "text", nullable: false, defaultValue: ""),
                    text_en = table.Column<string>(type: "text", nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_word", x => x.word_id);
                    table.ForeignKey(
                        name: "FK_word_ayah_verse_id",
                        column: x => x.verse_id,
                        principalSchema: "quran",
                        principalTable: "ayah",
                        principalColumn: "ayah_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_word_verse_id_word_ordered",
                schema: "quran",
                table: "word",
                columns: new[] { "verse_id", "word_ordered" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "word",
                schema: "quran");
        }
    }
}

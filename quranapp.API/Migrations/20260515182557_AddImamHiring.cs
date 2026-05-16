using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddImamHiring : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "hiring");

            migrationBuilder.CreateTable(
                name: "imam_hiring_posts",
                schema: "hiring",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    mosque_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    requirements = table.Column<string>(type: "text", nullable: false),
                    salary_range = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    contact_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    posted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imam_hiring_posts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imam_applications",
                schema: "hiring",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    post_id = table.Column<int>(type: "integer", nullable: false),
                    applicant_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    applicant_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    cover_letter = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    applied_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imam_applications", x => x.id);
                    table.ForeignKey(
                        name: "FK_imam_applications_imam_hiring_posts_post_id",
                        column: x => x.post_id,
                        principalSchema: "hiring",
                        principalTable: "imam_hiring_posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "pronunciation",
                table: "arabic_letters",
                keyColumn: "id",
                keyValue: 1,
                column: "viseme_timeline",
                value: "[\n    {\"start\": 0.00, \"end\": 0.13, \"mouth\": \"wide_aa\"},\n    {\"start\": 0.13, \"end\": 0.27, \"mouth\": \"open\"},\n    {\"start\": 0.27, \"end\": 0.41, \"mouth\": \"open\"},\n    {\"start\": 0.41, \"end\": 1.36, \"mouth\": \"idle\"},\n    {\"start\": 1.36, \"end\": 1.41, \"mouth\": \"open\"},\n    {\"start\": 1.41, \"end\": 1.46, \"mouth\": \"open\"},\n    {\"start\": 1.46, \"end\": 1.67, \"mouth\": \"open\"},\n    {\"start\": 1.67, \"end\": 2.07, \"mouth\": \"idle\"},\n    {\"start\": 2.31, \"end\": 2.38, \"mouth\": \"wide_aa\"},\n    {\"start\": 2.63, \"end\": 2.71, \"mouth\": \"idle\"},\n    {\"start\": 3.65, \"end\": 3.70, \"mouth\": \"wide_aa\"},\n    {\"start\": 3.70, \"end\": 3.84, \"mouth\": \"bite\"},\n    {\"start\": 3.84, \"end\": 4.05, \"mouth\": \"open\"},\n    {\"start\": 4.05, \"end\": 4.54, \"mouth\": \"idle\"},\n    {\"start\": 5.88, \"end\": 5.93, \"mouth\": \"wide_aa\"},\n    {\"start\": 5.93, \"end\": 6.07, \"mouth\": \"open\"},\n    {\"start\": 6.07, \"end\": 6.28, \"mouth\": \"open\"},\n    {\"start\": 6.28, \"end\": 6.59, \"mouth\": \"idle\"}\n]");

            migrationBuilder.CreateIndex(
                name: "IX_imam_applications_post_id",
                schema: "hiring",
                table: "imam_applications",
                column: "post_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "imam_applications",
                schema: "hiring");

            migrationBuilder.DropTable(
                name: "imam_hiring_posts",
                schema: "hiring");

            migrationBuilder.UpdateData(
                schema: "pronunciation",
                table: "arabic_letters",
                keyColumn: "id",
                keyValue: 1,
                column: "viseme_timeline",
                value: "[\n  {\"start\":0.00,\"end\":0.13,\"mouth\":\"wide_aa\"},\n  {\"start\":0.13,\"end\":0.27,\"mouth\":\"open\"},\n  {\"start\":0.27,\"end\":0.41,\"mouth\":\"open\"},\n  {\"start\":0.41,\"end\":1.36,\"mouth\":\"idle\"},\n  {\"start\":1.36,\"end\":1.41,\"mouth\":\"open\"},\n  {\"start\":1.41,\"end\":1.46,\"mouth\":\"open\"},\n  {\"start\":1.46,\"end\":1.67,\"mouth\":\"open\"},\n  {\"start\":1.67,\"end\":2.07,\"mouth\":\"idle\"},\n  {\"start\":2.07,\"end\":2.12,\"mouth\":\"open\"},\n  {\"start\":2.12,\"end\":2.17,\"mouth\":\"open\"},\n  {\"start\":2.17,\"end\":2.31,\"mouth\":\"open\"},\n  {\"start\":2.31,\"end\":2.38,\"mouth\":\"wide_aa\"},\n  {\"start\":2.38,\"end\":2.47,\"mouth\":\"idle\"},\n  {\"start\":2.47,\"end\":2.58,\"mouth\":\"wide_aa\"},\n  {\"start\":2.58,\"end\":2.63,\"mouth\":\"open\"},\n  {\"start\":2.63,\"end\":2.71,\"mouth\":\"idle\"},\n  {\"start\":2.71,\"end\":2.82,\"mouth\":\"open\"},\n  {\"start\":2.82,\"end\":2.94,\"mouth\":\"idle\"},\n  {\"start\":2.94,\"end\":2.99,\"mouth\":\"open\"},\n  {\"start\":2.99,\"end\":3.11,\"mouth\":\"open\"},\n  {\"start\":3.11,\"end\":3.25,\"mouth\":\"open\"},\n  {\"start\":3.25,\"end\":3.59,\"mouth\":\"idle\"},\n  {\"start\":3.59,\"end\":3.65,\"mouth\":\"open\"},\n  {\"start\":3.65,\"end\":3.70,\"mouth\":\"wide_aa\"},\n  {\"start\":3.70,\"end\":3.84,\"mouth\":\"bite\"},\n  {\"start\":3.84,\"end\":4.05,\"mouth\":\"open\"},\n  {\"start\":4.05,\"end\":4.54,\"mouth\":\"idle\"},\n  {\"start\":4.54,\"end\":4.63,\"mouth\":\"open\"},\n  {\"start\":4.63,\"end\":4.71,\"mouth\":\"idle\"},\n  {\"start\":4.71,\"end\":4.88,\"mouth\":\"open\"},\n  {\"start\":4.88,\"end\":5.03,\"mouth\":\"idle\"},\n  {\"start\":5.03,\"end\":5.24,\"mouth\":\"open\"},\n  {\"start\":5.24,\"end\":5.82,\"mouth\":\"idle\"},\n  {\"start\":5.82,\"end\":5.88,\"mouth\":\"open\"},\n  {\"start\":5.88,\"end\":5.93,\"mouth\":\"wide_aa\"},\n  {\"start\":5.93,\"end\":6.07,\"mouth\":\"open\"},\n  {\"start\":6.07,\"end\":6.28,\"mouth\":\"open\"},\n  {\"start\":6.28,\"end\":6.59,\"mouth\":\"idle\"}\n]");
        }
    }
}

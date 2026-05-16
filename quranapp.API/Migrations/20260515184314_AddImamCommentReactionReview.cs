using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class AddImamCommentReactionReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "imam_post_comments",
                schema: "hiring",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    post_id = table.Column<int>(type: "integer", nullable: false),
                    author_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    author_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    content = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imam_post_comments", x => x.id);
                    table.ForeignKey(
                        name: "FK_imam_post_comments_imam_hiring_posts_post_id",
                        column: x => x.post_id,
                        principalSchema: "hiring",
                        principalTable: "imam_hiring_posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "imam_post_reactions",
                schema: "hiring",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    post_id = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    client_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imam_post_reactions", x => x.id);
                    table.ForeignKey(
                        name: "FK_imam_post_reactions_imam_hiring_posts_post_id",
                        column: x => x.post_id,
                        principalSchema: "hiring",
                        principalTable: "imam_hiring_posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "imam_post_reviews",
                schema: "hiring",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    post_id = table.Column<int>(type: "integer", nullable: false),
                    reviewer_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    rating = table.Column<int>(type: "integer", nullable: false),
                    review_text = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imam_post_reviews", x => x.id);
                    table.ForeignKey(
                        name: "FK_imam_post_reviews_imam_hiring_posts_post_id",
                        column: x => x.post_id,
                        principalSchema: "hiring",
                        principalTable: "imam_hiring_posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_imam_post_comments_post_id",
                schema: "hiring",
                table: "imam_post_comments",
                column: "post_id");

            migrationBuilder.CreateIndex(
                name: "ix_reactions_post_client_type",
                schema: "hiring",
                table: "imam_post_reactions",
                columns: new[] { "post_id", "client_id", "type" });

            migrationBuilder.CreateIndex(
                name: "IX_imam_post_reviews_post_id",
                schema: "hiring",
                table: "imam_post_reviews",
                column: "post_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "imam_post_comments",
                schema: "hiring");

            migrationBuilder.DropTable(
                name: "imam_post_reactions",
                schema: "hiring");

            migrationBuilder.DropTable(
                name: "imam_post_reviews",
                schema: "hiring");
        }
    }
}

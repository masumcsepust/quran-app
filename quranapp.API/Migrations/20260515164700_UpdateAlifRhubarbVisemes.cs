using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quranapp.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAlifRhubarbVisemes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "pronunciation",
                table: "arabic_letters",
                keyColumn: "id",
                keyValue: 1,
                column: "viseme_timeline",
                value: "[\n  {\"start\":0.00,\"end\":0.13,\"mouth\":\"wide_aa\"},\n  {\"start\":0.13,\"end\":0.27,\"mouth\":\"open\"},\n  {\"start\":0.27,\"end\":0.41,\"mouth\":\"open\"},\n  {\"start\":0.41,\"end\":1.36,\"mouth\":\"idle\"},\n  {\"start\":1.36,\"end\":1.41,\"mouth\":\"open\"},\n  {\"start\":1.41,\"end\":1.46,\"mouth\":\"open\"},\n  {\"start\":1.46,\"end\":1.67,\"mouth\":\"open\"},\n  {\"start\":1.67,\"end\":2.07,\"mouth\":\"idle\"},\n  {\"start\":2.07,\"end\":2.12,\"mouth\":\"open\"},\n  {\"start\":2.12,\"end\":2.17,\"mouth\":\"open\"},\n  {\"start\":2.17,\"end\":2.31,\"mouth\":\"open\"},\n  {\"start\":2.31,\"end\":2.38,\"mouth\":\"wide_aa\"},\n  {\"start\":2.38,\"end\":2.47,\"mouth\":\"idle\"},\n  {\"start\":2.47,\"end\":2.58,\"mouth\":\"wide_aa\"},\n  {\"start\":2.58,\"end\":2.63,\"mouth\":\"open\"},\n  {\"start\":2.63,\"end\":2.71,\"mouth\":\"idle\"},\n  {\"start\":2.71,\"end\":2.82,\"mouth\":\"open\"},\n  {\"start\":2.82,\"end\":2.94,\"mouth\":\"idle\"},\n  {\"start\":2.94,\"end\":2.99,\"mouth\":\"open\"},\n  {\"start\":2.99,\"end\":3.11,\"mouth\":\"open\"},\n  {\"start\":3.11,\"end\":3.25,\"mouth\":\"open\"},\n  {\"start\":3.25,\"end\":3.59,\"mouth\":\"idle\"},\n  {\"start\":3.59,\"end\":3.65,\"mouth\":\"open\"},\n  {\"start\":3.65,\"end\":3.70,\"mouth\":\"wide_aa\"},\n  {\"start\":3.70,\"end\":3.84,\"mouth\":\"bite\"},\n  {\"start\":3.84,\"end\":4.05,\"mouth\":\"open\"},\n  {\"start\":4.05,\"end\":4.54,\"mouth\":\"idle\"},\n  {\"start\":4.54,\"end\":4.63,\"mouth\":\"open\"},\n  {\"start\":4.63,\"end\":4.71,\"mouth\":\"idle\"},\n  {\"start\":4.71,\"end\":4.88,\"mouth\":\"open\"},\n  {\"start\":4.88,\"end\":5.03,\"mouth\":\"idle\"},\n  {\"start\":5.03,\"end\":5.24,\"mouth\":\"open\"},\n  {\"start\":5.24,\"end\":5.82,\"mouth\":\"idle\"},\n  {\"start\":5.82,\"end\":5.88,\"mouth\":\"open\"},\n  {\"start\":5.88,\"end\":5.93,\"mouth\":\"wide_aa\"},\n  {\"start\":5.93,\"end\":6.07,\"mouth\":\"open\"},\n  {\"start\":6.07,\"end\":6.28,\"mouth\":\"open\"},\n  {\"start\":6.28,\"end\":6.59,\"mouth\":\"idle\"}\n]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "pronunciation",
                table: "arabic_letters",
                keyColumn: "id",
                keyValue: 1,
                column: "viseme_timeline",
                value: "[\n  {\"start\":0.0,\"end\":0.027,\"mouth\":\"round\"},\n  {\"start\":0.027,\"end\":0.053,\"mouth\":\"wide_aa\"},\n  {\"start\":0.053,\"end\":0.105,\"mouth\":\"round\"},\n  {\"start\":0.106,\"end\":0.132,\"mouth\":\"wide_aa\"},\n  {\"start\":0.132,\"end\":0.288,\"mouth\":\"round\"},\n  {\"start\":0.288,\"end\":0.419,\"mouth\":\"open\"},\n  {\"start\":0.419,\"end\":1.385,\"mouth\":\"idle\"},\n  {\"start\":1.386,\"end\":1.542,\"mouth\":\"round\"},\n  {\"start\":1.542,\"end\":1.673,\"mouth\":\"open\"},\n  {\"start\":1.673,\"end\":2.091,\"mouth\":\"idle\"},\n  {\"start\":2.091,\"end\":2.195,\"mouth\":\"round\"},\n  {\"start\":2.195,\"end\":2.3,\"mouth\":\"open\"},\n  {\"start\":2.3,\"end\":2.483,\"mouth\":\"round\"},\n  {\"start\":2.483,\"end\":2.535,\"mouth\":\"open\"},\n  {\"start\":2.535,\"end\":2.665,\"mouth\":\"round\"},\n  {\"start\":2.666,\"end\":2.718,\"mouth\":\"wide_aa\"},\n  {\"start\":2.718,\"end\":2.874,\"mouth\":\"round\"},\n  {\"start\":2.875,\"end\":2.927,\"mouth\":\"open\"},\n  {\"start\":2.927,\"end\":3.057,\"mouth\":\"round\"},\n  {\"start\":3.057,\"end\":3.162,\"mouth\":\"wide_aa\"},\n  {\"start\":3.162,\"end\":3.266,\"mouth\":\"open\"},\n  {\"start\":3.266,\"end\":3.606,\"mouth\":\"idle\"},\n  {\"start\":3.606,\"end\":3.736,\"mouth\":\"round\"},\n  {\"start\":3.737,\"end\":3.841,\"mouth\":\"wide_aa\"},\n  {\"start\":3.841,\"end\":4.024,\"mouth\":\"open\"},\n  {\"start\":4.024,\"end\":4.598,\"mouth\":\"idle\"},\n  {\"start\":4.599,\"end\":4.781,\"mouth\":\"open\"},\n  {\"start\":4.781,\"end\":4.938,\"mouth\":\"round\"},\n  {\"start\":4.938,\"end\":5.043,\"mouth\":\"open\"},\n  {\"start\":5.043,\"end\":5.147,\"mouth\":\"wide_aa\"},\n  {\"start\":5.147,\"end\":5.278,\"mouth\":\"open\"},\n  {\"start\":5.278,\"end\":5.852,\"mouth\":\"idle\"},\n  {\"start\":5.852,\"end\":5.905,\"mouth\":\"round\"},\n  {\"start\":5.905,\"end\":6.087,\"mouth\":\"wide_aa\"},\n  {\"start\":6.088,\"end\":6.244,\"mouth\":\"open\"},\n  {\"start\":6.244,\"end\":6.61,\"mouth\":\"idle\"}\n]");
        }
    }
}

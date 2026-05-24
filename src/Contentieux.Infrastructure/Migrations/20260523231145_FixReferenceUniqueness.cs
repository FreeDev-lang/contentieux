using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contentieux.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixReferenceUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_cases_ReferenceNumber_CourtId",
                table: "cases");

            migrationBuilder.AddColumn<int>(
                name: "FilingYear",
                table: "cases",
                type: "integer",
                nullable: false,
                computedColumnSql: "EXTRACT(YEAR FROM \"FilingDate\")::int",
                stored: true);

            migrationBuilder.CreateIndex(
                name: "ix_cases_reference_court_year",
                table: "cases",
                columns: new[] { "ReferenceNumber", "CourtId", "FilingYear" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_cases_reference_court_year",
                table: "cases");

            migrationBuilder.DropColumn(
                name: "FilingYear",
                table: "cases");

            migrationBuilder.CreateIndex(
                name: "IX_cases_ReferenceNumber_CourtId",
                table: "cases",
                columns: new[] { "ReferenceNumber", "CourtId" },
                unique: true);
        }
    }
}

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

            // FilingYear is a STORED generated column. PostgreSQL requires the
            // generation expression to be IMMUTABLE, but EXTRACT(YEAR FROM
            // <timestamptz>) is only STABLE (its result depends on the session
            // time zone), so a fresh database build fails with 42P17. Wrap the
            // extraction in a function declared IMMUTABLE that pins the zone to
            // UTC, which makes the result deterministic and accepted by the
            // generated-column constraint.
            migrationBuilder.Sql(
                "CREATE OR REPLACE FUNCTION marw_filing_year(timestamptz) RETURNS int " +
                "AS $$ SELECT EXTRACT(YEAR FROM ($1 AT TIME ZONE 'UTC'))::int $$ " +
                "LANGUAGE sql IMMUTABLE;");

            migrationBuilder.AddColumn<int>(
                name: "FilingYear",
                table: "cases",
                type: "integer",
                nullable: false,
                computedColumnSql: "marw_filing_year(\"FilingDate\")",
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

            migrationBuilder.Sql("DROP FUNCTION IF EXISTS marw_filing_year(timestamptz);");

            migrationBuilder.CreateIndex(
                name: "IX_cases_ReferenceNumber_CourtId",
                table: "cases",
                columns: new[] { "ReferenceNumber", "CourtId" },
                unique: true);
        }
    }
}

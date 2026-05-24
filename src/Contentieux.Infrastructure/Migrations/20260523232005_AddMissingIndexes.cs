using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contentieux.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "idx_parties_name",
                table: "parties",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "idx_invoices_number",
                table: "invoices",
                column: "InvoiceNumber");

            migrationBuilder.CreateIndex(
                name: "idx_contracts_number",
                table: "contracts",
                column: "ContractNumber");

            migrationBuilder.CreateIndex(
                name: "idx_cases_filing_date",
                table: "cases",
                column: "FilingDate",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "idx_cases_status",
                table: "cases",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_parties_name",
                table: "parties");

            migrationBuilder.DropIndex(
                name: "idx_invoices_number",
                table: "invoices");

            migrationBuilder.DropIndex(
                name: "idx_contracts_number",
                table: "contracts");

            migrationBuilder.DropIndex(
                name: "idx_cases_filing_date",
                table: "cases");

            migrationBuilder.DropIndex(
                name: "idx_cases_status",
                table: "cases");
        }
    }
}

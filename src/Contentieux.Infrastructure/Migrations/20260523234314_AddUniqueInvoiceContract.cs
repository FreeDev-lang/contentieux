using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contentieux.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueInvoiceContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_invoices_number",
                table: "invoices");

            migrationBuilder.DropIndex(
                name: "idx_contracts_number",
                table: "contracts");

            migrationBuilder.CreateIndex(
                name: "uq_invoices_number",
                table: "invoices",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_contracts_number",
                table: "contracts",
                column: "ContractNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "uq_invoices_number",
                table: "invoices");

            migrationBuilder.DropIndex(
                name: "uq_contracts_number",
                table: "contracts");

            migrationBuilder.CreateIndex(
                name: "idx_invoices_number",
                table: "invoices",
                column: "InvoiceNumber");

            migrationBuilder.CreateIndex(
                name: "idx_contracts_number",
                table: "contracts",
                column: "ContractNumber");
        }
    }
}

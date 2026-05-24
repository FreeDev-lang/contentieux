using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contentieux.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCaseDirectionAssignedIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "idx_cases_direction",
                table: "cases",
                column: "DirectionId");

            migrationBuilder.CreateIndex(
                name: "idx_cases_assigned",
                table: "cases",
                column: "AssignedTo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_cases_direction",
                table: "cases");

            migrationBuilder.DropIndex(
                name: "idx_cases_assigned",
                table: "cases");
        }
    }
}

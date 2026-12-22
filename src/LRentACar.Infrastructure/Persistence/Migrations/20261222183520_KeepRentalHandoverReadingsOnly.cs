using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class KeepRentalHandoverReadingsOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The business requested handover reference data only. Never discard a populated return reading.
            // Hold the table lock through the migration transaction so an older host cannot race this guard.
            migrationBuilder.Sql("""
                EXEC(N'
                    IF EXISTS (
                        SELECT 1 FROM [dbo].[RentalServices] WITH (TABLOCKX, HOLDLOCK)
                        WHERE [ReturnOdometerKm] IS NOT NULL OR [ReturnFuelPercent] IS NOT NULL
                    )
                        THROW 51000, ''Return readings contain data; review before removing the columns.'', 1;
                ');
                """);

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_ReturnFuelPercent",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_ReturnOdometerKm",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "ReturnFuelPercent",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "ReturnOdometerKm",
                table: "RentalServices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReturnFuelPercent",
                table: "RentalServices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReturnOdometerKm",
                table: "RentalServices",
                type: "int",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_ReturnFuelPercent",
                table: "RentalServices",
                sql: "[ReturnFuelPercent] IS NULL OR [ReturnFuelPercent] BETWEEN 0 AND 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_ReturnOdometerKm",
                table: "RentalServices",
                sql: "[ReturnOdometerKm] IS NULL OR ([ReturnOdometerKm] >= 0 AND ([HandoverOdometerKm] IS NULL OR [ReturnOdometerKm] >= [HandoverOdometerKm]))");
        }
    }
}

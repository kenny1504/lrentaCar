using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalAdditionalCharges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalChargesJson",
                table: "RentalServices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<decimal>(
                name: "AdditionalChargesTotal",
                table: "RentalServices",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesJson",
                table: "RentalServices",
                sql: "ISJSON([AdditionalChargesJson]) = 1 AND LEFT(LTRIM([AdditionalChargesJson]), 1) = '['");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesTotal",
                table: "RentalServices",
                sql: "[AdditionalChargesTotal] >= 0 AND [AdditionalChargesTotal] < [Total]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesJson",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesTotal",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "AdditionalChargesJson",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "AdditionalChargesTotal",
                table: "RentalServices");
        }
    }
}

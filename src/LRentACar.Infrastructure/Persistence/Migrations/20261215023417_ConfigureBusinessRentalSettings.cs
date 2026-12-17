using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureBusinessRentalSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinimumRentalDays",
                table: "BusinessSettings",
                type: "int",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "YearsInBusiness",
                table: "BusinessSettings",
                type: "int",
                nullable: false,
                defaultValue: 13);

            migrationBuilder.AddColumn<int>(
                name: "YearsInBusinessReferenceYear",
                table: "BusinessSettings",
                type: "int",
                nullable: false,
                defaultValue: 2026);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinimumRentalDays",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "YearsInBusiness",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "YearsInBusinessReferenceYear",
                table: "BusinessSettings");
        }
    }
}

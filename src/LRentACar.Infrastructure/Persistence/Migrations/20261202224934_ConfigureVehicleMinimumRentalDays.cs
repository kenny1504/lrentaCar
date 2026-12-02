using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureVehicleMinimumRentalDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinimumRentalDays",
                table: "Vehicles",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinimumRentalDays",
                table: "Vehicles");
        }
    }
}

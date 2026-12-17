using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicleUnitsAndRentalPlates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "VehiclePlate",
                table: "RentalServices",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VehicleUnitId",
                table: "RentalServices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VehicleUnits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Plate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NormalizedPlate = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleUnits", x => x.Id);
                    table.CheckConstraint("CK_VehicleUnits_Plate", "LEN(LTRIM(RTRIM([Plate]))) > 0 AND LEN([NormalizedPlate]) > 0");
                    table.ForeignKey(
                        name: "FK_VehicleUnits_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RentalServices_VehicleUnitId_Status_PickupAt_ReturnAt",
                table: "RentalServices",
                columns: new[] { "VehicleUnitId", "Status", "PickupAt", "ReturnAt" });

            migrationBuilder.CreateIndex(
                name: "IX_VehicleUnits_NormalizedPlate",
                table: "VehicleUnits",
                column: "NormalizedPlate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleUnits_VehicleId_IsActive",
                table: "VehicleUnits",
                columns: new[] { "VehicleId", "IsActive" });

            migrationBuilder.AddForeignKey(
                name: "FK_RentalServices_VehicleUnits_VehicleUnitId",
                table: "RentalServices",
                column: "VehicleUnitId",
                principalTable: "VehicleUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RentalServices_VehicleUnits_VehicleUnitId",
                table: "RentalServices");

            migrationBuilder.DropTable(
                name: "VehicleUnits");

            migrationBuilder.DropIndex(
                name: "IX_RentalServices_VehicleUnitId_Status_PickupAt_ReturnAt",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "VehiclePlate",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "VehicleUnitId",
                table: "RentalServices");
        }
    }
}

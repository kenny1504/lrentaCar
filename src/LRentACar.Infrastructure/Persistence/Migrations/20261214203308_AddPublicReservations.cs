using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubmissionFingerprint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleName = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    VehicleSlug = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    VehiclePhotoPath = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    PickupLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickupLocationName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PickupLocationAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReturnLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReturnLocationName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ReturnLocationAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    PickupAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZoneId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    RentalUnits = table.Column<int>(type: "int", nullable: false),
                    MinimumRentalDays = table.Column<int>(type: "int", nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CustomerFirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    CustomerMobilePhone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CustomerAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CustomerCity = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.CheckConstraint("CK_Reservations_Amounts", "[RentalUnits] > 0 AND [UnitPrice] > 0 AND [Total] > 0");
                    table.CheckConstraint("CK_Reservations_Dates", "[ReturnAt] > [PickupAt]");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_SubmissionId",
                table: "Reservations",
                column: "SubmissionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_VehicleId_PickupAt_ReturnAt",
                table: "Reservations",
                columns: new[] { "VehicleId", "PickupAt", "ReturnAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalVehicleConditionAndEvidence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HandoverFuelPercent",
                table: "RentalServices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HandoverOdometerKm",
                table: "RentalServices",
                type: "int",
                nullable: true);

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

            migrationBuilder.CreateTable(
                name: "RentalEvidencePhotos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RentalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Length = table.Column<long>(type: "bigint", nullable: false),
                    UploadedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalEvidencePhotos", x => x.Id);
                    table.CheckConstraint("CK_RentalEvidencePhotos_Length", "[Length] > 0 AND [Length] <= 5242880");
                    table.ForeignKey(
                        name: "FK_RentalEvidencePhotos_RentalServices_RentalId",
                        column: x => x.RentalId,
                        principalTable: "RentalServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_HandoverFuelPercent",
                table: "RentalServices",
                sql: "[HandoverFuelPercent] IS NULL OR [HandoverFuelPercent] BETWEEN 0 AND 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_HandoverOdometerKm",
                table: "RentalServices",
                sql: "[HandoverOdometerKm] IS NULL OR [HandoverOdometerKm] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_ReturnFuelPercent",
                table: "RentalServices",
                sql: "[ReturnFuelPercent] IS NULL OR [ReturnFuelPercent] BETWEEN 0 AND 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_ReturnOdometerKm",
                table: "RentalServices",
                sql: "[ReturnOdometerKm] IS NULL OR ([ReturnOdometerKm] >= 0 AND ([HandoverOdometerKm] IS NULL OR [ReturnOdometerKm] >= [HandoverOdometerKm]))");

            migrationBuilder.CreateIndex(
                name: "IX_RentalEvidencePhotos_ExpiresAtUtc",
                table: "RentalEvidencePhotos",
                column: "ExpiresAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_RentalEvidencePhotos_RentalId_UploadedAtUtc",
                table: "RentalEvidencePhotos",
                columns: new[] { "RentalId", "UploadedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_RentalEvidencePhotos_StorageKey",
                table: "RentalEvidencePhotos",
                column: "StorageKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RentalEvidencePhotos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_HandoverFuelPercent",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_HandoverOdometerKm",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_ReturnFuelPercent",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_ReturnOdometerKm",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "HandoverFuelPercent",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "HandoverOdometerKm",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "ReturnFuelPercent",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "ReturnOdometerKm",
                table: "RentalServices");
        }
    }
}

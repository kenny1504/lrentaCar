using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomersAndRentalServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAtUtc",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAtUtc",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    MobilePhone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    IdentityDocumentType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdentityDocumentNumber = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NormalizedIdentityDocument = table.Column<string>(type: "nvarchar(110)", maxLength: 110, nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    LicenseCountry = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    LicenseExpiresOn = table.Column<DateOnly>(type: "date", nullable: true),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CustomerDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Length = table.Column<long>(type: "bigint", nullable: false),
                    UploadedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerDocuments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RentalServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubmissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubmissionFingerprint = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Number = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ReservationId = table.Column<long>(type: "bigint", nullable: true),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleName = table.Column<string>(type: "nvarchar(140)", maxLength: 140, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(201)", maxLength: 201, nullable: false),
                    PickupAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    QuoteSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentsSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RentalServices", x => x.Id);
                    table.CheckConstraint("CK_RentalServices_Amount", "[Total] > 0");
                    table.CheckConstraint("CK_RentalServices_Dates", "[ReturnAt] > [PickupAt]");
                    table.CheckConstraint("CK_RentalServices_Status", "[Status] IN ('Confirmed', 'Completed', 'Cancelled')");
                    table.ForeignKey(
                        name: "FK_RentalServices_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RentalServices_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerDocuments_CustomerId_Kind_UploadedAtUtc",
                table: "CustomerDocuments",
                columns: new[] { "CustomerId", "Kind", "UploadedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_NormalizedIdentityDocument",
                table: "Customers",
                column: "NormalizedIdentityDocument",
                unique: true,
                filter: "[NormalizedIdentityDocument] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RentalServices_CustomerId",
                table: "RentalServices",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_RentalServices_Number",
                table: "RentalServices",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RentalServices_ReservationId",
                table: "RentalServices",
                column: "ReservationId",
                unique: true,
                filter: "[ReservationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RentalServices_SubmissionId",
                table: "RentalServices",
                column: "SubmissionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RentalServices_VehicleId_Status_PickupAt_ReturnAt",
                table: "RentalServices",
                columns: new[] { "VehicleId", "Status", "PickupAt", "ReturnAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerDocuments");

            migrationBuilder.DropTable(
                name: "RentalServices");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropColumn(
                name: "CancelledAtUtc",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "Reservations");
        }
    }
}

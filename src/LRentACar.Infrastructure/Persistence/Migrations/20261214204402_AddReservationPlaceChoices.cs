using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationPlaceChoices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "ReturnLocationId",
                table: "Reservations",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "PickupLocationId",
                table: "Reservations",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "PickupPlaceCode",
                table: "Reservations",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "local");

            migrationBuilder.AddColumn<string>(
                name: "ReturnPlaceCode",
                table: "Reservations",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "local");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Reservations]
                    WHERE [PickupPlaceCode] <> N'local' OR [ReturnPlaceCode] <> N'local'
                        OR [PickupLocationId] IS NULL OR [ReturnLocationId] IS NULL)
                    THROW 50010, 'The location-only schema cannot represent these reservations. Keep the current schema and restore from a verified backup if a rollback is required.', 1;
                """);
            migrationBuilder.DropColumn(
                name: "PickupPlaceCode",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ReturnPlaceCode",
                table: "Reservations");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReturnLocationId",
                table: "Reservations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PickupLocationId",
                table: "Reservations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}

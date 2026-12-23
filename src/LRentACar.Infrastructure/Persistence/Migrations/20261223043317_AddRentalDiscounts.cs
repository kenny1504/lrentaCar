using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalDiscounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesTotal",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_Amount",
                table: "RentalServices");

            migrationBuilder.AddColumn<string>(
                name: "DiscountsJson",
                table: "RentalServices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountsTotal",
                table: "RentalServices",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesTotal",
                table: "RentalServices",
                sql: "[AdditionalChargesTotal] >= 0 AND [AdditionalChargesTotal] < [Total] + [DiscountsTotal]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_Amount",
                table: "RentalServices",
                sql: "[Total] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_DiscountsJson",
                table: "RentalServices",
                sql: "ISJSON([DiscountsJson]) = 1 AND LEFT(LTRIM([DiscountsJson]), 1) = '['");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_DiscountsTotal",
                table: "RentalServices",
                sql: "[DiscountsTotal] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restoring the old schema must never discard a discount or leave its net total unexplained.
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM [dbo].[RentalServices] WITH (TABLOCKX, HOLDLOCK)
                    WHERE [DiscountsTotal] <> 0 OR [Total] <= 0
                        OR EXISTS (SELECT 1 FROM OPENJSON([DiscountsJson]))
                )
                    THROW 51000, 'Rental discounts exist; review and remove them through the application before restoring the previous schema.', 1;
                """);

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesTotal",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_Amount",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_DiscountsJson",
                table: "RentalServices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalServices_DiscountsTotal",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "DiscountsJson",
                table: "RentalServices");

            migrationBuilder.DropColumn(
                name: "DiscountsTotal",
                table: "RentalServices");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_AdditionalChargesTotal",
                table: "RentalServices",
                sql: "[AdditionalChargesTotal] >= 0 AND [AdditionalChargesTotal] < [Total]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalServices_Amount",
                table: "RentalServices",
                sql: "[Total] > 0");
        }
    }
}

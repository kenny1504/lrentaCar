using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureRentalPolicies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DepositUsd",
                table: "Vehicles",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DepositUsd",
                table: "Reservations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InsuranceIncluded",
                table: "Reservations",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InsuranceIncluded",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            // The business replaced the previous optional/three-day policy with two days.
            migrationBuilder.Sql("UPDATE [Vehicles] SET [MinimumRentalDays] = 2;");
            // Initial amounts belong to individual seed records, never to a category rule.
            migrationBuilder.Sql("""
                UPDATE [Vehicles]
                SET [DepositUsd] = 100.00
                WHERE [Id] IN (
                    '7209f6d1-88bf-4cfb-9b4b-000000000001',
                    '7209f6d1-88bf-4cfb-9b4b-000000000002',
                    '7209f6d1-88bf-4cfb-9b4b-000000000003',
                    '7209f6d1-88bf-4cfb-9b4b-000000000004',
                    '7209f6d1-88bf-4cfb-9b4b-000000000007',
                    '7209f6d1-88bf-4cfb-9b4b-000000000008')
                    AND [DepositUsd] IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DepositUsd",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "DepositUsd",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "InsuranceIncluded",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "InsuranceIncluded",
                table: "BusinessSettings");
        }
    }
}

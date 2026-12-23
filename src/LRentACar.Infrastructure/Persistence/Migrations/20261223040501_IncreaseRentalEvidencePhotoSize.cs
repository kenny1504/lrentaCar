using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class IncreaseRentalEvidencePhotoSize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalEvidencePhotos_Length",
                table: "RentalEvidencePhotos");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalEvidencePhotos_Length",
                table: "RentalEvidencePhotos",
                sql: "[Length] > 0 AND [Length] <= 20971520");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Never discard larger originals to restore the previous size limit.
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1 FROM [dbo].[RentalEvidencePhotos] WITH (TABLOCKX, HOLDLOCK)
                    WHERE [Length] > 5242880
                )
                    THROW 51000, 'Evidence photos exceed 5 MiB; review them before restoring the previous limit.', 1;
                """);

            migrationBuilder.DropCheckConstraint(
                name: "CK_RentalEvidencePhotos_Length",
                table: "RentalEvidencePhotos");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RentalEvidencePhotos_Length",
                table: "RentalEvidencePhotos",
                sql: "[Length] > 0 AND [Length] <= 5242880");
        }
    }
}

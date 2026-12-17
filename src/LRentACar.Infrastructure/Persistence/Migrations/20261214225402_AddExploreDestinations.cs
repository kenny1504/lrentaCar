using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LRentACar.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExploreDestinations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExplorePlaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    RegionEn = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    SummaryEn = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", maxLength: 30000, nullable: false),
                    BodyEn = table.Column<string>(type: "nvarchar(max)", maxLength: 30000, nullable: false),
                    Activities = table.Column<string>(type: "nvarchar(max)", maxLength: 6000, nullable: false),
                    ActivitiesEn = table.Column<string>(type: "nvarchar(max)", maxLength: 6000, nullable: false),
                    ContentSourceUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExplorePlaces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExploreSeedImports",
                columns: table => new
                {
                    PlaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Completed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExploreSeedImports", x => x.PlaceId);
                });

            migrationBuilder.CreateTable(
                name: "ExplorePhotos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    AltText = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    AltTextEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Attribution = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SourceUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    License = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExplorePhotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExplorePhotos_ExplorePlaces_PlaceId",
                        column: x => x.PlaceId,
                        principalTable: "ExplorePlaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExplorePhotos_PlaceId_SortOrder",
                table: "ExplorePhotos",
                columns: new[] { "PlaceId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ExplorePlaces_IsPublished_SortOrder",
                table: "ExplorePlaces",
                columns: new[] { "IsPublished", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ExplorePlaces_Slug",
                table: "ExplorePlaces",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExplorePhotos");

            migrationBuilder.DropTable(
                name: "ExploreSeedImports");

            migrationBuilder.DropTable(
                name: "ExplorePlaces");
        }
    }
}

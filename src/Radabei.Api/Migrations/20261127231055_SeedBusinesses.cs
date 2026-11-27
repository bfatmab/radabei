using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Radabei.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedBusinesses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Businesses",
                columns: new[] { "Id", "Address", "City", "Latitude", "Longitude", "Name", "Phone", "Type", "Website" },
                values: new object[,]
                {
                    { 1, "Venloer Straße 210", "Köln", 50.9497, 6.9180000000000001, "Rad Werkstatt Ehrenfeld", "0221 1234567", 0, null },
                    { 2, "Zülpicher Straße 45", "Köln", 50.929499999999997, 6.9370000000000003, "Speiche & Kette", null, 1, "https://speiche-kette.example" },
                    { 3, "Severinstraße 120", "Köln", 50.926499999999997, 6.9589999999999996, "Veedel Velo", null, 2, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

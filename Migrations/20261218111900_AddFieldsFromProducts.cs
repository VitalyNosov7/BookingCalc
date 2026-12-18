using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingCalc.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsFromProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PriceEffectiveDate",
                table: "Products",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "PriceEffectiveDate",
                value: new DateTime(2026, 12, 18, 14, 18, 59, 302, DateTimeKind.Local).AddTicks(8275));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "PriceEffectiveDate",
                value: new DateTime(2026, 12, 18, 14, 18, 59, 304, DateTimeKind.Local).AddTicks(6714));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "PriceEffectiveDate",
                value: new DateTime(2026, 12, 18, 14, 18, 59, 304, DateTimeKind.Local).AddTicks(6729));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PriceEffectiveDate",
                table: "Products");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingCalc.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsFromProducts_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1,
                column: "PriceEffectiveDate",
                value: new DateTime(2026, 12, 18, 14, 34, 13, 398, DateTimeKind.Local).AddTicks(9307));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 2,
                column: "PriceEffectiveDate",
                value: new DateTime(2026, 12, 18, 14, 34, 13, 400, DateTimeKind.Local).AddTicks(8506));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 3,
                column: "PriceEffectiveDate",
                value: new DateTime(2026, 12, 18, 14, 34, 13, 400, DateTimeKind.Local).AddTicks(8522));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}

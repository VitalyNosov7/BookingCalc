using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookingCalc.Migrations
{
    /// <inheritdoc />
    public partial class SyncDatabaseModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiscountTyps",
                columns: table => new
                {
                    DiscountTypeID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DiscountTypeName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscountTyps", x => x.DiscountTypeID);
                });

            migrationBuilder.CreateTable(
                name: "BookingDiscounts",
                columns: table => new
                {
                    BookingDiscountID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookingDiscountName = table.Column<string>(type: "TEXT", nullable: false),
                    BookingDiscountValue = table.Column<int>(type: "INTEGER", nullable: false),
                    BookingDiscountTypeID = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingDiscounts", x => x.BookingDiscountID);
                    table.ForeignKey(
                        name: "FK_BookingDiscounts_DiscountTyps_BookingDiscountTypeID",
                        column: x => x.BookingDiscountTypeID,
                        principalTable: "DiscountTyps",
                        principalColumn: "DiscountTypeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "DiscountTyps",
                columns: new[] { "DiscountTypeID", "DiscountTypeName" },
                values: new object[,]
                {
                    { 1, "Проценты" },
                    { 2, "Значение" },
                    { 3, "Кешбек" }
                });

            migrationBuilder.InsertData(
                table: "BookingDiscounts",
                columns: new[] { "BookingDiscountID", "BookingDiscountName", "BookingDiscountTypeID", "BookingDiscountValue" },
                values: new object[,]
                {
                    { 1, "Скидка 10%", 1, 10 },
                    { 2, "Скидка 20%", 1, 20 },
                    { 3, "Скидка 30%", 1, 30 },
                    { 4, "Скидка 5000 руб.", 2, 5000 },
                    { 5, "Кешбек 20%", 3, 20 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingDiscounts_BookingDiscountTypeID",
                table: "BookingDiscounts",
                column: "BookingDiscountTypeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingDiscounts");

            migrationBuilder.DropTable(
                name: "DiscountTyps");
        }
    }
}

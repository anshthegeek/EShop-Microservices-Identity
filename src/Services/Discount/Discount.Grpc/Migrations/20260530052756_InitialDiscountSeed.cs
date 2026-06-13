using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Discount.Grpc.Migrations
{
    /// <inheritdoc />
    public partial class InitialDiscountSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Coupons",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductName = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupons", x => x.ID);
                });

            migrationBuilder.InsertData(
                table: "Coupons",
                columns: new[] { "ID", "Amount", "Description", "ProductName" },
                values: new object[,]
                {
                    { 1, 300, "IPhone Discount", "IPhone X" },
                    { 2, 90, "Samsung Discount", "Samsung" },
                    { 3, 100, "Xiaomi Discount", "Xiaomi Mi" },
                    { 4, 50, "Redmi Discount", "Redmi" },
                    { 5, 120, "OnePlus Discount", "OnePlus" },
                    { 6, 80, "Huawei Discount", "Huawei Plus" },
                    { 7, 46, "Namit Discount", "Namit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Coupons");
        }
    }
}

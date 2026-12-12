using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau củ hữu cơ", "Rau xanh và rau củ sạch mỗi ngày tại Nutri Mart" },
                    { 2, "Trái cây tươi", "Trái cây tươi theo mùa, có nguồn gốc rõ ràng" },
                    { 3, "Thịt, cá & trứng", "Thực phẩm tươi sống được bảo quản lạnh" },
                    { 4, "Sữa & thực phẩm lạnh", "Sữa, sữa chua và thực phẩm cần bảo quản mát" },
                    { 5, "Thực phẩm khô & đồ uống", "Ngũ cốc, hạt dinh dưỡng và đồ uống lành mạnh" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8938501000011", 1, 28500m, "Cải kale hữu cơ Nutri Mart", 42 },
                    { 2, "8938501000028", 1, 18000m, "Cải bó xôi tươi", 60 },
                    { 3, "8938501000035", 1, 32000m, "Cà chua hữu cơ", 35 },
                    { 4, "8938501000042", 2, 55000m, "Táo Fuji nhập khẩu", 40 },
                    { 5, "8938501000059", 2, 25000m, "Chuối cau chín tự nhiên", 55 },
                    { 6, "8938501000066", 2, 30000m, "Cam sành mọng nước", 48 },
                    { 7, "8938501000073", 3, 89000m, "Ức gà phi lê tươi", 25 },
                    { 8, "8938501000080", 3, 35000m, "Trứng gà thả vườn hộp 10 quả", 50 },
                    { 9, "8938501000097", 3, 220000m, "Cá hồi phi lê Na Uy", 12 },
                    { 10, "8938501000103", 4, 36000m, "Sữa tươi nguyên chất 1 lít", 30 },
                    { 11, "8938501000110", 4, 8500m, "Sữa chua không đường", 80 },
                    { 12, "8938501000127", 4, 42000m, "Phô mai lát dinh dưỡng", 20 },
                    { 13, "8938501000134", 5, 45000m, "Gạo lứt hữu cơ túi 1 kg", 22 },
                    { 14, "8938501000141", 5, 120000m, "Hạt điều rang không muối", 15 },
                    { 15, "8938501000158", 5, 28000m, "Nước ép táo không đường", 33 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

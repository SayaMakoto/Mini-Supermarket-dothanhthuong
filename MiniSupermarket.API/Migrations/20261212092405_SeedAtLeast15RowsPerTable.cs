using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedAtLeast15RowsPerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 7, "Đồ đông lạnh", "Thực phẩm đông lạnh bảo quản đúng nhiệt độ" },
                    { 8, "Gia vị tự nhiên", "Gia vị sạch, nguồn gốc rõ ràng" },
                    { 9, "Ngũ cốc dinh dưỡng", "Ngũ cốc nguyên hạt và thực phẩm dinh dưỡng" },
                    { 10, "Bánh mì & bánh tươi", "Bánh tươi dùng trong ngày" },
                    { 11, "Đồ dùng nhà bếp", "Vật dụng thiết yếu cho gia đình" },
                    { 12, "Chăm sóc cá nhân", "Sản phẩm chăm sóc cá nhân hằng ngày" },
                    { 13, "Vệ sinh nhà cửa", "Sản phẩm vệ sinh gia đình" },
                    { 14, "Thực phẩm chay", "Thực phẩm chay và nguyên liệu thực vật" },
                    { 15, "Đặc sản địa phương", "Đặc sản chọn lọc từ các vùng miền" },
                    { 16, "Hàng tiêu dùng", "Các mặt hàng tiêu dùng thiết yếu" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, null, "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, null, "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, null, "Đặng Thu Hà", "Vàng", "0912345678", 210 },
                    { 7, null, "Bùi Minh Khang", "Chuẩn", "0923456789", 15 },
                    { 8, null, "Ngô Thùy Dương", "Bạc", "0934567890", 75 },
                    { 9, null, "Đỗ Quốc Hưng", "Vàng", "0945678901", 185 },
                    { 10, null, "Mai Ngọc Lan", "Chuẩn", "0967890123", 25 },
                    { 11, null, "Trương Gia Bảo", "Bạc", "0978901234", 95 },
                    { 12, null, "Vũ Thanh Tâm", "Vàng", "0889012345", 260 },
                    { 13, null, "Phan Mỹ Linh", "Chuẩn", "0890123456", 5 },
                    { 14, null, "Lý Hoàng Phúc", "Bạc", "0902233445", 110 },
                    { 15, null, "Cao Thảo Vy", "Vàng", "0913344556", 340 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), 28500m, 1 },
                    { 2, 2, new DateTime(2026, 12, 2, 9, 30, 0, 0, DateTimeKind.Utc), 18000m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nguyễn Minh Anh", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAPdMReJ0S4OsBHbkTmRKYCMcqEEQGxI/HvWT14jAt2Ihw==", "Cashier", "cashier01" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trần Hoàng Nam", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAARTfcnzskAzdMf3lZOUJkbH/xgnZSxFHPBAv2dQzmRr9A==", "Cashier", "cashier02" },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lê Ngọc Hà", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAUAXIK4lV6A98RWtGuXXQkCYXB3RfGa6NqlkHVKCbeOxg==", "Cashier", "cashier03" },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Phạm Quốc Bảo", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAYtr2Hs4+NmbBYjwqhGYWx6WgH/PXL5RJSZmduRCnCSnA==", "Cashier", "cashier04" },
                    { 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Võ Thảo My", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAcaNojJlVaYsc7gnMnAP3uFm22M4SViHiV1Pyt3EHYfoA==", "Cashier", "cashier05" },
                    { 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Đặng Gia Huy", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAjDZJsl4pBuQt2NWZLelf4r0Am/8TpnCBm/6hwMkF+zZg==", "Cashier", "cashier06" },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bùi Khánh Linh", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAnZChmKILebJrpuVWIeEYB01QPuCo0kWLyqQuQ2+P65ZQ==", "Cashier", "cashier07" },
                    { 10, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Phan Tuấn Kiệt", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAApHF0y4ldTtuLaMVXS9yEMWxWpct4FArP84GZOvoS8ykg==", "Cashier", "cashier08" },
                    { 11, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Hoàng Yến Nhi", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAuTCB/bbW6qfUxOj2Uqkwa5UZ2QRBBP6VZP6q08XyEZWw==", "Cashier", "cashier09" },
                    { 12, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Đỗ Thành Long", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAxqCSHw1qVw7Ym26lpH9RffH9gcax4bI/S09DIujR2cQQ==", "Cashier", "cashier10" },
                    { 13, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dương Mai Chi", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAA2NZ3zAzYgqYkhjtCKaO4YuIzAXJoATkEBJc3U11+AlHw==", "Cashier", "cashier11" },
                    { 14, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ngô Đức Minh", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAA4sXhxCjRRaDE0c60n9hRBRJqhH41rHMP7J0+4PHLfTYQ==", "Cashier", "cashier12" },
                    { 15, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mai Phương Thảo", true, "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAA+P2Q8Y/Y4E4tg3uJ7rRnlTA8a1ZYgWnu4R3ysE+90+Sw==", "Cashier", "cashier13" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 28500m },
                    { 2, 2, 2, 1, 18000m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 3, 3, new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), 32000m, 3 },
                    { 4, 4, new DateTime(2026, 12, 4, 10, 30, 0, 0, DateTimeKind.Utc), 55000m, 4 },
                    { 5, 5, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), 25000m, 5 },
                    { 6, 6, new DateTime(2026, 12, 6, 11, 30, 0, 0, DateTimeKind.Utc), 30000m, 6 },
                    { 7, 7, new DateTime(2026, 12, 7, 12, 0, 0, 0, DateTimeKind.Utc), 89000m, 7 },
                    { 8, 8, new DateTime(2026, 12, 8, 12, 30, 0, 0, DateTimeKind.Utc), 35000m, 8 },
                    { 9, 9, new DateTime(2026, 12, 9, 13, 0, 0, 0, DateTimeKind.Utc), 220000m, 9 },
                    { 10, 10, new DateTime(2026, 12, 10, 13, 30, 0, 0, DateTimeKind.Utc), 36000m, 10 },
                    { 11, 11, new DateTime(2026, 12, 11, 14, 0, 0, 0, DateTimeKind.Utc), 8500m, 11 },
                    { 12, 12, new DateTime(2026, 12, 12, 14, 30, 0, 0, DateTimeKind.Utc), 42000m, 12 },
                    { 13, 13, new DateTime(2026, 12, 13, 15, 0, 0, 0, DateTimeKind.Utc), 45000m, 13 },
                    { 14, 14, new DateTime(2026, 12, 14, 15, 30, 0, 0, DateTimeKind.Utc), 120000m, 14 },
                    { 15, 15, new DateTime(2026, 12, 15, 16, 0, 0, 0, DateTimeKind.Utc), 28500m, 15 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 3, 3, 3, 1, 32000m },
                    { 4, 4, 4, 1, 55000m },
                    { 5, 5, 5, 1, 25000m },
                    { 6, 6, 6, 1, 30000m },
                    { 7, 7, 7, 1, 89000m },
                    { 8, 8, 8, 1, 35000m },
                    { 9, 9, 9, 1, 220000m },
                    { 10, 10, 10, 1, 36000m },
                    { 11, 11, 11, 1, 8500m },
                    { 12, 12, 12, 1, 42000m },
                    { 13, 13, 13, 1, 45000m },
                    { 14, 14, 14, 1, 120000m },
                    { 15, 15, 1, 1, 28500m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);
        }
    }
}

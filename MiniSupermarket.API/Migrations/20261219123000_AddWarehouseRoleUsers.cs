using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    [DbContext(typeof(SupermarketDbContext))]
    [Migration("20261219123000_AddWarehouseRoleUsers")]
    public partial class AddWarehouseRoleUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 16, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), "Quản lý kho", true, "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", "Warehouse", "warehouse" },
                    { 17, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), "Nguyễn Minh Khoa", true, "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", "Warehouse", "warehouse01" },
                    { 18, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), "Trần Ngọc Hân", true, "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", "Warehouse", "warehouse02" },
                    { 19, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), "Lê Quốc Thịnh", true, "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", "Warehouse", "warehouse03" },
                    { 20, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), "Phạm Thùy Trang", true, "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", "Warehouse", "warehouse04" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var userId = 16; userId <= 20; userId++)
                migrationBuilder.DeleteData(table: "Users", keyColumn: "UserId", keyValue: userId);
        }
    }
}

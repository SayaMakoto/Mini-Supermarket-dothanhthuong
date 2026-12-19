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
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT [Users] ON;
                BEGIN TRY
                    INSERT INTO [Users] ([UserId], [CreatedAt], [FullName], [IsActive], [PasswordHash], [Role], [Username])
                    VALUES
                    (16, '2026-01-01T00:00:00.0000000', N'Quản lý kho', 1, N'AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==', N'Warehouse', N'warehouse'),
                    (17, '2026-01-01T00:00:00.0000000', N'Nguyễn Minh Khoa', 1, N'AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==', N'Warehouse', N'warehouse01'),
                    (18, '2026-01-01T00:00:00.0000000', N'Trần Ngọc Hân', 1, N'AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==', N'Warehouse', N'warehouse02'),
                    (19, '2026-01-01T00:00:00.0000000', N'Lê Quốc Thịnh', 1, N'AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==', N'Warehouse', N'warehouse03'),
                    (20, '2026-01-01T00:00:00.0000000', N'Phạm Thùy Trang', 1, N'AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==', N'Warehouse', N'warehouse04');
                    SET IDENTITY_INSERT [Users] OFF;
                END TRY
                BEGIN CATCH
                    SET IDENTITY_INSERT [Users] OFF;
                    THROW;
                END CATCH;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [Users] WHERE [UserId] BETWEEN 16 AND 20;");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Nạp sẵn các danh mục hàng hóa phù hợp với cửa hàng thực phẩm xanh Nutri Mart
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau xanh và rau củ sạch mỗi ngày tại Nutri Mart" },
                new Category { CategoryId = 2, CategoryName = "Trái cây tươi", Description = "Trái cây tươi theo mùa, có nguồn gốc rõ ràng" },
                new Category { CategoryId = 3, CategoryName = "Thịt, cá & trứng", Description = "Thực phẩm tươi sống được bảo quản lạnh" },
                new Category { CategoryId = 4, CategoryName = "Sữa & thực phẩm lạnh", Description = "Sữa, sữa chua và thực phẩm cần bảo quản mát" },
                new Category { CategoryId = 5, CategoryName = "Thực phẩm khô & đồ uống", Description = "Ngũ cốc, hạt dinh dưỡng và đồ uống lành mạnh" }
            );

            // Nạp sẵn 15 sản phẩm mẫu để kiểm thử POS thu ngân và quản lý tồn kho
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8938501000011", ProductName = "Cải kale hữu cơ Nutri Mart", Price = 28500m, StockQuantity = 42, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8938501000028", ProductName = "Cải bó xôi tươi", Price = 18000m, StockQuantity = 60, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8938501000035", ProductName = "Cà chua hữu cơ", Price = 32000m, StockQuantity = 35, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "8938501000042", ProductName = "Táo Fuji nhập khẩu", Price = 55000m, StockQuantity = 40, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "8938501000059", ProductName = "Chuối cau chín tự nhiên", Price = 25000m, StockQuantity = 55, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "8938501000066", ProductName = "Cam sành mọng nước", Price = 30000m, StockQuantity = 48, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "8938501000073", ProductName = "Ức gà phi lê tươi", Price = 89000m, StockQuantity = 25, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "8938501000080", ProductName = "Trứng gà thả vườn hộp 10 quả", Price = 35000m, StockQuantity = 50, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "8938501000097", ProductName = "Cá hồi phi lê Na Uy", Price = 220000m, StockQuantity = 12, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "8938501000103", ProductName = "Sữa tươi nguyên chất 1 lít", Price = 36000m, StockQuantity = 30, CategoryId = 4 },
                new Product { ProductId = 11, Barcode = "8938501000110", ProductName = "Sữa chua không đường", Price = 8500m, StockQuantity = 80, CategoryId = 4 },
                new Product { ProductId = 12, Barcode = "8938501000127", ProductName = "Phô mai lát dinh dưỡng", Price = 42000m, StockQuantity = 20, CategoryId = 4 },
                new Product { ProductId = 13, Barcode = "8938501000134", ProductName = "Gạo lứt hữu cơ túi 1 kg", Price = 45000m, StockQuantity = 22, CategoryId = 5 },
                new Product { ProductId = 14, Barcode = "8938501000141", ProductName = "Hạt điều rang không muối", Price = 120000m, StockQuantity = 15, CategoryId = 5 },
                new Product { ProductId = 15, Barcode = "8938501000158", ProductName = "Nước ép táo không đường", Price = 28000m, StockQuantity = 33, CategoryId = 5 }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );
        }
    }
}

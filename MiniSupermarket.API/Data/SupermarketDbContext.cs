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
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(user => user.Username)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(order => order.Customer)
                .WithMany()
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Order)
                .WithMany(order => order.OrderDetails)
                .HasForeignKey(detail => detail.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Product)
                .WithMany()
                .HasForeignKey(detail => detail.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tài khoản mặc định dùng PasswordHasher của ASP.NET Core; mật khẩu mẫu là 123456.
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    FullName = "Quản trị viên",
                    PasswordHash = "AQAAAAIAAYagAAAAEAARIjNEVWZ3iJmqu8zd7v9beM38/rDCq5QIQb9fxyMcTbTS7+2d/1D1jeksUJiSHA==",
                    Role = "Admin",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    UserId = 2,
                    Username = "cashier",
                    FullName = "Nhân viên thu ngân",
                    PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==",
                    Role = "Cashier",
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new User { UserId = 3, Username = "cashier01", FullName = "Nguyễn Minh Anh", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAPdMReJ0S4OsBHbkTmRKYCMcqEEQGxI/HvWT14jAt2Ihw==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 4, Username = "cashier02", FullName = "Trần Hoàng Nam", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAARTfcnzskAzdMf3lZOUJkbH/xgnZSxFHPBAv2dQzmRr9A==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 5, Username = "cashier03", FullName = "Lê Ngọc Hà", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAUAXIK4lV6A98RWtGuXXQkCYXB3RfGa6NqlkHVKCbeOxg==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 6, Username = "cashier04", FullName = "Phạm Quốc Bảo", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAYtr2Hs4+NmbBYjwqhGYWx6WgH/PXL5RJSZmduRCnCSnA==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 7, Username = "cashier05", FullName = "Võ Thảo My", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAcaNojJlVaYsc7gnMnAP3uFm22M4SViHiV1Pyt3EHYfoA==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 8, Username = "cashier06", FullName = "Đặng Gia Huy", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAjDZJsl4pBuQt2NWZLelf4r0Am/8TpnCBm/6hwMkF+zZg==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 9, Username = "cashier07", FullName = "Bùi Khánh Linh", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAnZChmKILebJrpuVWIeEYB01QPuCo0kWLyqQuQ2+P65ZQ==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 10, Username = "cashier08", FullName = "Phan Tuấn Kiệt", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAApHF0y4ldTtuLaMVXS9yEMWxWpct4FArP84GZOvoS8ykg==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 11, Username = "cashier09", FullName = "Hoàng Yến Nhi", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAuTCB/bbW6qfUxOj2Uqkwa5UZ2QRBBP6VZP6q08XyEZWw==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 12, Username = "cashier10", FullName = "Đỗ Thành Long", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAAxqCSHw1qVw7Ym26lpH9RffH9gcax4bI/S09DIujR2cQQ==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 13, Username = "cashier11", FullName = "Dương Mai Chi", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAA2NZ3zAzYgqYkhjtCKaO4YuIzAXJoATkEBJc3U11+AlHw==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 14, Username = "cashier12", FullName = "Ngô Đức Minh", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAA4sXhxCjRRaDE0c60n9hRBRJqhH41rHMP7J0+4PHLfTYQ==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 15, Username = "cashier13", FullName = "Mai Phương Thảo", PasswordHash = "AQAAAAIAAYagAAAAEAAAAAAAAAAAAAAAAAAAAA+P2Q8Y/Y4E4tg3uJ7rRnlTA8a1ZYgWnu4R3ysE+90+Sw==", Role = "Cashier", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 16, Username = "warehouse", FullName = "Quản lý kho", PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 17, Username = "warehouse01", FullName = "Nguyễn Minh Khoa", PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 18, Username = "warehouse02", FullName = "Trần Ngọc Hân", PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 19, Username = "warehouse03", FullName = "Lê Quốc Thịnh", PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { UserId = 20, Username = "warehouse04", FullName = "Phạm Thùy Trang", PasswordHash = "AQAAAAIAAYagAAAAEP/u3cy7qpmId2ZVRDMiEQATuyeSjQjdufk+HT7wYI1x8QinBo43HQIrbE/4b2NX7g==", Role = "Warehouse", IsActive = true, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Nạp sẵn các danh mục hàng hóa phù hợp với cửa hàng thực phẩm xanh Nutri Mart
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau củ hữu cơ", Description = "Rau xanh và rau củ sạch mỗi ngày tại Nutri Mart" },
                new Category { CategoryId = 2, CategoryName = "Trái cây tươi", Description = "Trái cây tươi theo mùa, có nguồn gốc rõ ràng" },
                new Category { CategoryId = 3, CategoryName = "Thịt, cá & trứng", Description = "Thực phẩm tươi sống được bảo quản lạnh" },
                new Category { CategoryId = 4, CategoryName = "Sữa & thực phẩm lạnh", Description = "Sữa, sữa chua và thực phẩm cần bảo quản mát" },
                new Category { CategoryId = 5, CategoryName = "Thực phẩm khô & đồ uống", Description = "Ngũ cốc, hạt dinh dưỡng và đồ uống lành mạnh" },
                new Category { CategoryId = 7, CategoryName = "Đồ đông lạnh", Description = "Thực phẩm đông lạnh bảo quản đúng nhiệt độ" },
                new Category { CategoryId = 8, CategoryName = "Gia vị tự nhiên", Description = "Gia vị sạch, nguồn gốc rõ ràng" },
                new Category { CategoryId = 9, CategoryName = "Ngũ cốc dinh dưỡng", Description = "Ngũ cốc nguyên hạt và thực phẩm dinh dưỡng" },
                new Category { CategoryId = 10, CategoryName = "Bánh mì & bánh tươi", Description = "Bánh tươi dùng trong ngày" },
                new Category { CategoryId = 11, CategoryName = "Đồ dùng nhà bếp", Description = "Vật dụng thiết yếu cho gia đình" },
                new Category { CategoryId = 12, CategoryName = "Chăm sóc cá nhân", Description = "Sản phẩm chăm sóc cá nhân hằng ngày" },
                new Category { CategoryId = 13, CategoryName = "Vệ sinh nhà cửa", Description = "Sản phẩm vệ sinh gia đình" },
                new Category { CategoryId = 14, CategoryName = "Thực phẩm chay", Description = "Thực phẩm chay và nguyên liệu thực vật" },
                new Category { CategoryId = 15, CategoryName = "Đặc sản địa phương", Description = "Đặc sản chọn lọc từ các vùng miền" },
                new Category { CategoryId = 16, CategoryName = "Hàng tiêu dùng", Description = "Các mặt hàng tiêu dùng thiết yếu" }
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
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "105 Trần Đình Xu, phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "92 Nguyễn Trãi, phường Bến Thành, Thành phố Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "58B Nguyễn Đình Chiểu, phường Tân Định, Thành phố Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "45-47 Lê Duẩn, phường Sài Gòn, Thành phố Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "611/20 Điện Biên Phủ, phường Bàn Cờ, Thành phố Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Đặng Thu Hà", PhoneNumber = "0912345678", Address = "99 Trần Quốc Thảo, phường Xuân Hòa, Thành phố Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Bùi Minh Khang", PhoneNumber = "0923456789", Address = "82 Bà Huyện Thanh Quan, phường Nhiêu Lộc, Thành phố Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 8, CustomerName = "Ngô Thùy Dương", PhoneNumber = "0934567890", Address = "130 đường 46, phường Vĩnh Hội, Thành phố Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 75 },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Quốc Hưng", PhoneNumber = "0945678901", Address = "531 Vĩnh Khánh, phường Khánh Hội, Thành phố Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 185 },
                new Customer { CustomerId = 10, CustomerName = "Mai Ngọc Lan", PhoneNumber = "0967890123", Address = "18 Đoàn Như Hài, phường Xóm Chiếu, Thành phố Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 25 },
                new Customer { CustomerId = 11, CustomerName = "Trương Gia Bảo", PhoneNumber = "0978901234", Address = "53A Trần Phú, phường Chợ Quán, Thành phố Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 95 },
                new Customer { CustomerId = 12, CustomerName = "Vũ Thanh Tâm", PhoneNumber = "0889012345", Address = "45 Phước Hưng, phường An Đông, Thành phố Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 260 },
                new Customer { CustomerId = 13, CustomerName = "Phan Mỹ Linh", PhoneNumber = "0890123456", Address = "527 Hồng Bàng, phường Chợ Lớn, Thành phố Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 5 },
                new Customer { CustomerId = 14, CustomerName = "Lý Hoàng Phúc", PhoneNumber = "0902233445", Address = "107 Cao Văn Lầu, phường Bình Tiên, Thành phố Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 110 },
                new Customer { CustomerId = 15, CustomerName = "Cao Thảo Vy", PhoneNumber = "0913344556", Address = "154 Tháp Mười, phường Bình Tây, Thành phố Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 340 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc), TotalAmount = 28500m, UserId = 1, CustomerId = 1 },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc), TotalAmount = 18000m, UserId = 2, CustomerId = 2 },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc), TotalAmount = 32000m, UserId = 3, CustomerId = 3 },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 12, 4, 10, 30, 0, DateTimeKind.Utc), TotalAmount = 55000m, UserId = 4, CustomerId = 4 },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 12, 5, 11, 0, 0, DateTimeKind.Utc), TotalAmount = 25000m, UserId = 5, CustomerId = 5 },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 12, 6, 11, 30, 0, DateTimeKind.Utc), TotalAmount = 30000m, UserId = 6, CustomerId = 6 },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc), TotalAmount = 89000m, UserId = 7, CustomerId = 7 },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 12, 8, 12, 30, 0, DateTimeKind.Utc), TotalAmount = 35000m, UserId = 8, CustomerId = 8 },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 12, 9, 13, 0, 0, DateTimeKind.Utc), TotalAmount = 220000m, UserId = 9, CustomerId = 9 },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 12, 10, 13, 30, 0, DateTimeKind.Utc), TotalAmount = 36000m, UserId = 10, CustomerId = 10 },
                new Order { OrderId = 11, OrderDate = new DateTime(2026, 12, 11, 14, 0, 0, DateTimeKind.Utc), TotalAmount = 8500m, UserId = 11, CustomerId = 11 },
                new Order { OrderId = 12, OrderDate = new DateTime(2026, 12, 12, 14, 30, 0, DateTimeKind.Utc), TotalAmount = 42000m, UserId = 12, CustomerId = 12 },
                new Order { OrderId = 13, OrderDate = new DateTime(2026, 12, 13, 15, 0, 0, DateTimeKind.Utc), TotalAmount = 45000m, UserId = 13, CustomerId = 13 },
                new Order { OrderId = 14, OrderDate = new DateTime(2026, 12, 14, 15, 30, 0, DateTimeKind.Utc), TotalAmount = 120000m, UserId = 14, CustomerId = 14 },
                new Order { OrderId = 15, OrderDate = new DateTime(2026, 12, 15, 16, 0, 0, DateTimeKind.Utc), TotalAmount = 28500m, UserId = 15, CustomerId = 15 }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 28500m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 18000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 32000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 55000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 25000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 30000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 1, UnitPrice = 89000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 35000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 220000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 36000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 8500m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 42000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 45000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 120000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 1, Quantity = 1, UnitPrice = 28500m }
            );
        }
    }
}

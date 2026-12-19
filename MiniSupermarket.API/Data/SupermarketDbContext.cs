using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Helpers;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server (7 bảng)
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<User> Users { get; set; } // Buổi 4: tài khoản nhân viên & phân quyền

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Giá trị mặc định ở mức cơ sở dữ liệu =====
            modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
            modelBuilder.Entity<Order>().Property(o => o.OrderDate).HasDefaultValueSql("GETDATE()");

            // Tên đăng nhập không được trùng nhau
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            // ===== Quan hệ giữa các bảng =====
            // Nhà cung cấp 1 - N Sản phẩm (xóa nhà cung cấp thì SupplierId của sản phẩm về NULL)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.SetNull);

            // Khách hàng 1 - N Hóa đơn (xóa khách hàng thì hóa đơn vẫn giữ, CustomerId về NULL)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Hóa đơn 1 - N Chi tiết hóa đơn (xóa hóa đơn thì xóa luôn các dòng chi tiết)
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Sản phẩm 1 - N Chi tiết hóa đơn (không cho xóa sản phẩm đã từng bán)
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Dữ liệu mẫu (Data Seeding): Siêu thị Mini Sakura - hàng Nhật =====
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt Nhật", Description = "Mochi, bánh gạo senbei, kẹo dẻo, snack rong biển" },
                new Category { CategoryId = 2, CategoryName = "Trà & Đồ uống Nhật", Description = "Trà xanh matcha, trà lúa mạch, nước ngọt ramune" },
                new Category { CategoryId = 3, CategoryName = "Mì, Cơm & Thực phẩm ăn liền Nhật", Description = "Mì udon, ramen, soba, cơm và cháo ăn liền" },
                new Category { CategoryId = 4, CategoryName = "Gia vị & Nước chấm Nhật", Description = "Nước tương shoyu, miso, sốt teriyaki, giấm gạo" },
                new Category { CategoryId = 5, CategoryName = "Rong biển & Thực phẩm khô Nhật", Description = "Rong biển nori, wakame, cá bào, mè rang" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Cường", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );

            // Nhà cung cấp hàng Nhật (tên giả định, dùng cho đồ án)
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { SupplierId = 1, SupplierName = "Sakura Foods Import", ContactName = "Tanaka Hiroshi", PhoneNumber = "0281234567", Email = "contact@sakurafoods.example", Address = "Quận 1, TP. HCM", Country = "Nhật Bản" },
                new Supplier { SupplierId = 2, SupplierName = "Tokyo Fresh Trading", ContactName = "Sato Yuki", PhoneNumber = "0287654321", Email = "sales@tokyofresh.example", Address = "Quận 7, TP. HCM", Country = "Nhật Bản" },
                new Supplier { SupplierId = 3, SupplierName = "Osaka Snack Co.", ContactName = "Suzuki Ken", PhoneNumber = "0289998877", Email = "info@osakasnack.example", Address = "Quận Tân Bình, TP. HCM", Country = "Nhật Bản" }
            );

            // Sản phẩm hàng Nhật mẫu (giá bán minh họa, đơn vị VNĐ)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "4900000000011", ProductName = "Bánh Mochi đậu đỏ", Price = 45000m, StockQuantity = 60, CategoryId = 1, SupplierId = 3 },
                new Product { ProductId = 2, Barcode = "4900000000022", ProductName = "Snack rong biển", Price = 32000m, StockQuantity = 120, CategoryId = 1, SupplierId = 3 },
                new Product { ProductId = 3, Barcode = "4900000000033", ProductName = "Trà xanh Matcha chai", Price = 28000m, StockQuantity = 90, CategoryId = 2, SupplierId = 2 },
                new Product { ProductId = 4, Barcode = "4900000000044", ProductName = "Mì Udon ăn liền", Price = 38000m, StockQuantity = 75, CategoryId = 3, SupplierId = 1 },
                new Product { ProductId = 5, Barcode = "4900000000055", ProductName = "Nước tương Shoyu", Price = 52000m, StockQuantity = 40, CategoryId = 4, SupplierId = 1 },
                new Product { ProductId = 6, Barcode = "4900000000066", ProductName = "Kẹo dẻo trái cây Nhật", Price = 35000m, StockQuantity = 100, CategoryId = 1, SupplierId = 3 },
                new Product { ProductId = 7, Barcode = "4900000000077", ProductName = "Trà lúa mạch Mugicha", Price = 30000m, StockQuantity = 70, CategoryId = 2, SupplierId = 2 },
                new Product { ProductId = 8, Barcode = "4900000000088", ProductName = "Nước ngọt Ramune vị nho", Price = 25000m, StockQuantity = 110, CategoryId = 2, SupplierId = 2 },
                new Product { ProductId = 9, Barcode = "4900000000099", ProductName = "Mì Ramen vị Shoyu", Price = 42000m, StockQuantity = 85, CategoryId = 3, SupplierId = 1 },
                new Product { ProductId = 10, Barcode = "4900000000101", ProductName = "Sốt Teriyaki", Price = 48000m, StockQuantity = 50, CategoryId = 4, SupplierId = 1 },
                new Product { ProductId = 11, Barcode = "4900000000112", ProductName = "Miso trắng", Price = 65000m, StockQuantity = 35, CategoryId = 4, SupplierId = 1 },
                new Product { ProductId = 12, Barcode = "4900000000123", ProductName = "Rong biển Nori sấy", Price = 55000m, StockQuantity = 60, CategoryId = 5, SupplierId = 1 }
            );

            // ===== Buổi 4: 15 tài khoản mẫu phân quyền (mật khẩu ban đầu: 123456) =====
            modelBuilder.Entity<User>().HasData(
                SeedUser(1, "admin01", "Nguyễn Quản Trị", "Admin"),
                SeedUser(2, "admin02", "Trần Giám Đốc", "Admin"),
                SeedUser(3, "cashier01", "Lê Thu Ngân", "Cashier"),
                SeedUser(4, "cashier02", "Phạm Bán Hàng", "Cashier"),
                SeedUser(5, "cashier03", "Hoàng Thu Ngân", "Cashier"),
                SeedUser(6, "cashier04", "Vũ Thị Quầy", "Cashier"),
                SeedUser(7, "cashier05", "Đỗ Bán Lẻ", "Cashier"),
                SeedUser(8, "ware01", "Ngô Quản Kho", "Warehouse"),
                SeedUser(9, "ware02", "Bùi Kiểm Kê", "Warehouse"),
                SeedUser(10, "ware03", "Dương Thủ Kho", "Warehouse"),
                SeedUser(11, "ware04", "Lý Nhập Hàng", "Warehouse"),
                SeedUser(12, "admin_backup", "Đặng Hỗ Trợ", "Admin"),
                SeedUser(13, "cashier06", "Hồ Ca Chiều", "Cashier"),
                SeedUser(14, "ware05", "Trương Vận Chuyển", "Warehouse"),
                SeedUser(15, "supervisor", "Mai Giám Sát", "Admin")
            );
        }

        // Hàm phụ trợ tạo tài khoản mẫu: mật khẩu ban đầu 123456 được băm PBKDF2
        private static User SeedUser(int id, string username, string fullName, string role) => new User
        {
            UserId = id,
            Username = username,
            FullName = fullName,
            Role = role,
            IsActive = true,
            PasswordHash = PasswordHasher.Hash("123456", username)
        };
    }
}

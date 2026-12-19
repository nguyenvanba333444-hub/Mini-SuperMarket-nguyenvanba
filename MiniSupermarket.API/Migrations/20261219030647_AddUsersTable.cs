using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersTable : Migration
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
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    StaffUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.SetNull);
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
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: true)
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
                    table.ForeignKey(
                        name: "FK_Products_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo & Đồ ăn vặt Nhật", "Mochi, bánh gạo senbei, kẹo dẻo, snack rong biển" },
                    { 2, "Trà & Đồ uống Nhật", "Trà xanh matcha, trà lúa mạch, nước ngọt ramune" },
                    { 3, "Mì, Cơm & Thực phẩm ăn liền Nhật", "Mì udon, ramen, soba, cơm và cháo ăn liền" },
                    { 4, "Gia vị & Nước chấm Nhật", "Nước tương shoyu, miso, sốt teriyaki, giấm gạo" },
                    { 5, "Rong biển & Thực phẩm khô Nhật", "Rong biển nori, wakame, cá bào, mè rang" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn An", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị Bích", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Minh Cường", "Chuẩn", "0983344556", 10 }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "SupplierId", "Address", "ContactName", "Country", "Email", "PhoneNumber", "SupplierName" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Tanaka Hiroshi", "Nhật Bản", "contact@sakurafoods.example", "0281234567", "Sakura Foods Import" },
                    { 2, "Quận 7, TP. HCM", "Sato Yuki", "Nhật Bản", "sales@tokyofresh.example", "0287654321", "Tokyo Fresh Trading" },
                    { 3, "Quận Tân Bình, TP. HCM", "Suzuki Ken", "Nhật Bản", "info@osakasnack.example", "0289998877", "Osaka Snack Co." }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "UkK3Cz5nZeNfSli9WkYKTxRTTQk3V+jJbvTHDcw2us4=", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "ziqwbW7X3JYOijXcfk8xWpyde0E0zdvtZfXFVZJaphs=", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "jYHBUfXWOiQKzK5qBvWQx7dwm21MEoEMX7gu0gavWmM=", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "ConHOPxjSVEDSxPteA+VNUN6cAVbQyrutU1GmYtv+4Y=", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "6zeO6ACgMgrzNcjTjc+WSGjc/+WMTyo1fqEnQZ0eHh0=", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "aMXg7vISCpBz7f4Gf7tS6CgMg9Ts+jd7HmGi9JRGUt4=", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "ehJCG/BG94W4nNrkUGXNsoTmfTGrkX7bWhgNy9quLcE=", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "1IlRUEDFLcFlFmDO/tzWv3WgUDql5ULwnFR+a0JPHOI=", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "POKzBWjC2HkdjC/lMe0mmkec1UpMSZhwAGJvbq/hnjo=", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "Uy1cAtqJX8ew0pP63b4WuoZsfWsBMQdBqWkTG5LrTV0=", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "iLUiIG90TLzzW9ib8uPYtcnFlZHvViOKnpomKOAuKqE=", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "l/QQb15mWsKEG2MJy21V6Z4OoajnMqDi9kBhdO6nuqU=", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "jQ1HxPXV7f5M/MFdY+/dStfk1gQx8LjOX3AiSCxnum4=", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "VbGjAgAo20phK7B6hWaFAwiUj3sSBmsnaH6Wo2uWnvI=", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "CRDN+jXpo30YaloRSb06p3BaC25UVpxvDmdSh3uXPi4=", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity", "SupplierId" },
                values: new object[,]
                {
                    { 1, "4900000000011", 1, 45000m, "Bánh Mochi đậu đỏ", 60, 3 },
                    { 2, "4900000000022", 1, 32000m, "Snack rong biển", 120, 3 },
                    { 3, "4900000000033", 2, 28000m, "Trà xanh Matcha chai", 90, 2 },
                    { 4, "4900000000044", 3, 38000m, "Mì Udon ăn liền", 75, 1 },
                    { 5, "4900000000055", 4, 52000m, "Nước tương Shoyu", 40, 1 },
                    { 6, "4900000000066", 1, 35000m, "Kẹo dẻo trái cây Nhật", 100, 3 },
                    { 7, "4900000000077", 2, 30000m, "Trà lúa mạch Mugicha", 70, 2 },
                    { 8, "4900000000088", 2, 25000m, "Nước ngọt Ramune vị nho", 110, 2 },
                    { 9, "4900000000099", 3, 42000m, "Mì Ramen vị Shoyu", 85, 1 },
                    { 10, "4900000000101", 4, 48000m, "Sốt Teriyaki", 50, 1 },
                    { 11, "4900000000112", 4, 65000m, "Miso trắng", 35, 1 },
                    { 12, "4900000000123", 5, 55000m, "Rong biển Nori sấy", 60, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SupplierId",
                table: "Products",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}

# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI SAKURA (MINISUPERMARKET SYSTEM)

> **Đề tài:** Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng – Siêu thị Mini Sakura (Hàng Nhật)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> **Buổi 2:** Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client)  
> **Buổi 3:** Tích hợp SQL Server & Entity Framework Core Code-First (Migrations, async/await, LINQ)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, Controllers, JWT Bearer, Entity Framework Core 8 (Code-First), LINQ, async/await
* **Frontend:** Windows Forms App (.NET 8.0), `System.Net.Http.Json`
* **Cơ sở dữ liệu:** Microsoft SQL Server (Entity Framework Core SqlServer, Migrations)
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-nguyenvanba/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa (bảng Categories)
│   │   ├── Product.cs                  # Thực thể Sản phẩm (bảng Products, khóa ngoại CategoryId, SupplierId)
│   │   ├── Supplier.cs                 # Nhà cung cấp hàng Nhật (bảng Suppliers)
│   │   ├── Order.cs                    # Hóa đơn bán hàng (bảng Orders)
│   │   ├── OrderDetail.cs              # Chi tiết hóa đơn (bảng OrderDetails)
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết (bảng Customers)
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # DbContext, DbSet & Data Seeding (Buổi 3)
│   ├── Migrations/                     # Mã Migration sinh bởi EF Core (Buổi 3)
│   ├── Controllers/
│   │   ├── CategoriesController.cs     # API CRUD & Tìm kiếm Nhóm hàng
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm, Kiểm tra trùng SĐT & phân quyền Xóa (Admin)
│   │   └── AuthController.cs           # Đăng nhập, cấp phát JWT Token (Buổi 2)
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # Giao diện Đăng nhập (Buổi 2)
│   ├── SessionManager.cs               # Lưu Token & Vai trò, gọi API kèm Bearer Token (Buổi 2)
│   ├── FormMain.cs                     # Menu chọn phân hệ quản lý
│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD & Search)
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🔐 3.1. Chức năng Bảo mật JWT (Buổi 2)
* **`AuthController`:** `POST /api/auth/login` kiểm tra tài khoản và cấp JWT Token (HS256, hạn 2 giờ).
* **Tài khoản mẫu:** `admin / 123456` (quyền Admin) và `cashier / 123456` (quyền Cashier).
* **Bảo vệ API:** `CategoriesController` dùng `[Authorize]`, có thêm `admin-dashboard` (chỉ Admin) và `staff-pos` (Admin, Cashier). `CustomersController` dùng `[Authorize(Roles = "Admin,Cashier")]`, riêng Xóa chỉ Admin.
* **Data Annotations** trên `Customer` (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`): dữ liệu sai trả về mã 400.
* **WinForms:** `FormLogin` đăng nhập, `SessionManager` lưu Token và Role, các form gọi API kèm Bearer Token; tài khoản Cashier bị khóa nút Xóa ở form Khách hàng.

---

## 🗄️ 3.2. Tích hợp SQL Server & EF Core Code-First (Buổi 3)
* **Thay thế In-Memory bằng SQL Server:** dữ liệu lưu vĩnh viễn trong CSDL `NguyenVanBaMiniSupermarketDb`, tắt máy hoặc khởi động lại API dữ liệu vẫn còn.
* **Code-First:** viết lớp `Category`, `Product`, `Customer` (Data Annotations `[Table]`, `[Key]`, `[ForeignKey]`...) rồi dùng Migration tự sinh bảng.
* **`SupermarketDbContext`:** khai báo `DbSet`, nạp dữ liệu mẫu (Data Seeding): 5 nhóm hàng và 3 khách hàng.
* **Controllers:** `CategoriesController` và `CustomersController` dùng `async/await`, `ToListAsync`, `FindAsync`, `SaveChangesAsync`, `AsNoTracking()`; vẫn giữ phân quyền JWT của Buổi 2.
* **Chuỗi kết nối:** khai báo trong `appsettings.json` (mục `ConnectionStrings:DefaultConnection`), đăng ký qua Dependency Injection trong `Program.cs`.
* **Cơ sở dữ liệu gồm 6 bảng:** `Categories`, `Products`, `Customers`, `Suppliers`, `Orders`, `OrderDetails`.
  * `Categories` 1 - N `Products`; `Suppliers` 1 - N `Products`.
  * `Customers` 1 - N `Orders`; `Orders` 1 - N `OrderDetails`; `Products` 1 - N `OrderDetails`.
* **Lệnh Migration (Package Manager Console):**
  ```powershell
  Add-Migration InitialCreateDatabase
  Update-Database
  # Mở rộng thêm 3 bảng Suppliers, Orders, OrderDetails
  Add-Migration AddSuppliersOrdersTables
  Update-Database
  ```

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Chuẩn bị cơ sở dữ liệu (Buổi 3)
1. Cài sẵn SQL Server (hoặc SQL Server Express) và SSMS.
2. Kiểm tra chuỗi kết nối `DefaultConnection` trong `MiniSupermarket.API/appsettings.json` đúng với máy của bạn.
3. Mở **Package Manager Console** (Default project = `MiniSupermarket.API`) và chạy `Add-Migration InitialCreateDatabase` rồi `Update-Database`.

### Cách chạy đồng thời cả 2 Project trên Visual Studio
1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties**.
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   * `MiniSupermarket.API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms (hiện màn hình đăng nhập trước).

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (ví dụ: `https://localhost:7123/api/`) tại `FormCategoryManagement.cs` và `FormCustomerManagement.cs` trùng khớp với cổng HTTPS đang chạy của `MiniSupermarket.API`.

---

## 👨‍💻 5. Tác giả
* **Họ tên sinh viên:** nguyenvanba
* **Mã sinh viên:** [Điền MSSV]
* **Lớp học phần:** [Điền tên lớp]

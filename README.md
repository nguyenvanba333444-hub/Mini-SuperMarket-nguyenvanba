# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI SAKURA (MINISUPERMARKET SYSTEM)

> **Đề tài:** Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng – Siêu thị Mini Sakura (Hàng Nhật)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 – Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)  
> **Buổi 2:** Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client)  
> **Buổi 3:** Tích hợp SQL Server & Entity Framework Core Code-First (Migrations, async/await, LINQ)  
> **Buổi 4:** Giao diện WinForms Shell (Sidebar & Main Workspace) và điều hướng phân quyền 3 vai trò Admin / Cashier / Warehouse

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
│   │   ├── Order.cs / OrderDetail.cs   # Hóa đơn & chi tiết hóa đơn (bảng Orders, OrderDetails)
│   │   ├── Customer.cs                 # Khách hàng thân thiết (bảng Customers)
│   │   ├── User.cs                     # Tài khoản nhân viên + vai trò (bảng Users) - Buổi 4
│   │   └── ApiDtos.cs                  # DTO: sản phẩm, tài khoản, thanh toán POS - Buổi 4
│   ├── Helpers/PasswordHasher.cs       # Băm mật khẩu PBKDF2-SHA256 - Buổi 4
│   ├── Data/SupermarketDbContext.cs    # DbContext, DbSet & Data Seeding (gồm 15 tài khoản mẫu)
│   ├── Migrations/                     # Mã Migration sinh bởi EF Core
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập từ bảng Users, cấp JWT (Buổi 2 + 4)
│   │   ├── CategoriesController.cs     # CRUD & Tìm kiếm Nhóm hàng (ghi: Admin, Warehouse)
│   │   ├── CustomersController.cs      # CRUD, Tìm kiếm, tra theo SĐT (Admin, Cashier)
│   │   ├── ProductsController.cs       # CRUD, tìm kiếm, tra theo mã vạch (ghi: Admin, Warehouse) - Buổi 4
│   │   ├── OrdersController.cs         # Thanh toán POS (giao dịch) & báo cáo nhanh (Admin) - Buổi 4
│   │   └── UsersController.cs          # Tạo / đặt lại mật khẩu / khóa tài khoản (chỉ Admin) - Buổi 4
│   └── Program.cs                      # Cấu hình dịch vụ & Swagger UI
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # Đăng nhập, mở FormMainShell
│   ├── SessionManager.cs               # Token, Username, Role + ApiClientService.Client dùng chung
│   ├── ApiDtos.cs                      # DTO phía Client (Product, CartItem, User, Report...)
│   ├── FormMainShell.cs                # KHUNG SHELL: Sidebar + Header + vùng nhúng Form con (Buổi 4)
│   ├── FormPOS.cs                      # Bán hàng quầy POS (Admin, Cashier)
│   ├── FormProductManagement.cs        # Quản lý Sản phẩm & Kho (Admin, Warehouse)
│   ├── FormCategoryManagement.cs       # Quản lý Nhóm hàng (Admin, Warehouse)
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng (Admin, Cashier)
│   ├── FormUserManagement.cs           # Quản trị Tài khoản (chỉ Admin)
│   └── FormQuickReport.cs              # Báo cáo doanh thu nhanh (chỉ Admin)
│
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🔐 3.1. Chức năng Bảo mật JWT (Buổi 2)
* **`AuthController`:** `POST /api/auth/login` kiểm tra tài khoản và cấp JWT Token (HS256, hạn 2 giờ).
* **Tài khoản mẫu:** từ Buổi 4 đã chuyển vào bảng `Users` (15 tài khoản, xem mục 3.3); các tài khoản cứng `admin` / `cashier` không còn dùng.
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
* **Cơ sở dữ liệu gồm 7 bảng:** `Categories`, `Products`, `Customers`, `Suppliers`, `Orders`, `OrderDetails` và `Users` (Buổi 4).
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

## 🧭 3.3. Kiến trúc Single-Form Shell & Phân quyền 3 vai trò (Buổi 4)
```text
┌────────────────────┬──────────────────────────────────────────────────────┐
│  panelSidebar      │  panelTopHeader  (tiêu đề màn hình & thông tin user) │
│  (Width = 230)     ├──────────────────────────────────────────────────────┤
│  🛒 MiniMart POS   │                                                      │
│  btnPOS            │  panelMainContent  (Dock = Fill)                     │
│  btnCategory       │  Nhúng động Form con: TopLevel = false,              │
│  btnProduct        │  FormBorderStyle = None, Dock = Fill                 │
│  btnCustomer       │                                                      │
│  btnReports        │                                                      │
│  btnUserManage     │                                                      │
│  [Đăng xuất]       │                                                      │
└────────────────────┴──────────────────────────────────────────────────────┘
```
* **`FormMainShell`:** một cửa sổ duy nhất; mỗi lần bấm menu sẽ đóng Form con cũ rồi nhúng Form con mới vào `panelMainContent` (hàm `OpenChildForm`), nút đang chọn được làm nổi bật (`HighlightActiveButton`), tiêu đề `lblTitle` đồng bộ theo màn hình.
* **Phân quyền hai lớp (Defense-in-Depth):** (1) `ApplyRolePermissions` ẩn/hiện nút Sidebar theo vai trò; (2) mỗi sự kiện bấm nút kiểm tra lại `SessionManager.CurrentRole`; (3) ở Backend, các Controller dùng `[Authorize(Roles = ...)]` nên dù gọi API trực tiếp vẫn bị chặn (403).
* **Đăng xuất:** xóa sạch `SessionManager` (Token, Username, Role) và quay về `FormLogin`.

| Vai trò | Form khởi chạy mặc định | Form được phép mở | Bị chặn |
|---|---|---|---|
| **Admin** | FormCategoryManagement | FormPOS, FormCategoryManagement, FormProductManagement, FormCustomerManagement, FormQuickReport, FormUserManagement | Không bị chặn |
| **Cashier** | FormPOS | FormPOS, FormCustomerManagement | Quản lý kho, sửa giá sản phẩm, xem báo cáo doanh thu, quản lý tài khoản |
| **Warehouse** | FormProductManagement | FormProductManagement, FormCategoryManagement | Bán hàng POS, xem doanh thu, tạo tài khoản, quản lý khách hàng |

**Tài khoản kiểm thử (mật khẩu ban đầu `123456`, lưu dạng băm PBKDF2 trong bảng `Users`):**

| Vai trò | Tên đăng nhập |
|---|---|
| Admin | `admin01`, `admin02`, `admin_backup`, `supervisor` |
| Cashier | `cashier01` ... `cashier06` |
| Warehouse | `ware01` ... `ware05` |

**Phân quyền ở Backend (API):**

| Endpoint | Quyền |
|---|---|
| `POST /api/auth/login` | Công khai |
| `GET /api/categories` | Mọi vai trò đã đăng nhập; `POST/PUT/DELETE`: Admin, Warehouse |
| `GET /api/products`, `/search`, `/barcode/{code}` | Admin, Cashier, Warehouse; `POST/PUT/DELETE`: Admin, Warehouse |
| `/api/customers/*` | Admin, Cashier (Xóa: chỉ Admin) |
| `POST /api/orders/checkout` | Admin, Cashier (một giao dịch: tạo hóa đơn, trừ kho, tích điểm) |
| `GET /api/orders/quick-report` | Chỉ Admin |
| `/api/users/*` | Chỉ Admin |

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Chuẩn bị cơ sở dữ liệu (Buổi 3)
1. Cài sẵn SQL Server (hoặc SQL Server Express) và SSMS.
2. Kiểm tra chuỗi kết nối `DefaultConnection` trong `MiniSupermarket.API/appsettings.json` đúng với máy của bạn.
3. Mở **Package Manager Console** (Default project = `MiniSupermarket.API`) và chạy `Add-Migration InitialCreateDatabase` rồi `Update-Database`.
4. **Buổi 4:** thêm bảng `Users` và 15 tài khoản mẫu bằng migration mới:
   ```powershell
   Add-Migration AddUsersTable
   Update-Database
   ```

### Cách chạy đồng thời cả 2 Project trên Visual Studio
1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties**.
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   * `MiniSupermarket.API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms (hiện màn hình đăng nhập trước).

Đăng nhập thử lần lượt `admin01`, `cashier01`, `ware01` (mật khẩu `123456`) để kiểm tra Sidebar thay đổi theo vai trò.

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (ví dụ: `https://localhost:7123/api/`) tại `SessionManager.cs` (lớp `ApiClientService`) và các Form cũ (`FormCategoryManagement.cs`, `FormCustomerManagement.cs`) trùng khớp với cổng HTTPS đang chạy của `MiniSupermarket.API`.

---

## 👨‍💻 5. Tác giả
* **Họ tên sinh viên:** nguyenvanba
* **Mã sinh viên:** [Điền MSSV]
* **Lớp học phần:** [Điền tên lớp]

# Siêu thị Mini Tổng hợp Đời Sống Xanh

Hệ thống quản lý bán hàng và tồn kho cho siêu thị mini gồm **ASP.NET Core Web API (.NET 9)** kết hợp **Entity Framework Core Code First** + **ADO.NET thuần (`MySqlConnector`)**, **Stored Procedures**, **Transaction chuẩn ACID** trên MySQL/MariaDB (XAMPP), ứng dụng Console thực hành ADO.NET (`Lab05_Tiet1_AdoNet`), và ứng dụng desktop **Windows Forms** theo kiến trúc **Single-Form Shell (`FormMainShell`)**.

- **Môn học:** Lập trình Ứng dụng .NET Core (`229162`)
- **Bài thực hành:** Buổi 5 — ADO.NET nâng cao (`MySqlConnector`), Stored Procedure & Giao dịch thanh toán POS chuẩn ACID (`MySqlTransaction`)
- **Nhánh:** `buoi_05`

---

## Mục lục

- [Kiến trúc & Công nghệ](#kiến-trúc--công-nghệ)
- [Nội dung Buổi 5 (ADO.NET, Stored Procedure & ACID Transaction)](#nội-dung-buổi-5-adonet-stored-procedure--acid-transaction)
- [Kiến trúc FormMainShell & Danh sách Form con động](#kiến-trúc-formmainshell--danh-sách-form-con-động)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Cơ sở dữ liệu & Dữ liệu mẫu](#cơ-sở-dữ-liệu--dữ-liệu-mẫu)
- [Hướng dẫn cài đặt & chạy trên Windows](#hướng-dẫn-cài-đặt--chạy-trên-windows)
- [Tài khoản thực hành & Xác thực JWT](#tài-khoản-thực-hành--xác-thực-jwt)
- [Bảng phân quyền 3 vai trò (Admin / Cashier / Warehouse)](#bảng-phân-quyền-3-vai-trò-admin--cashier--warehouse)
- [Danh sách API & Kịch bản kiểm thử ACID](#danh-sách-api--kịch-bản-kiểm-thử-acid)
- [Tác giả](#tác-giả)

---

## Kiến trúc & Công nghệ

| Thành phần | Công nghệ sử dụng |
| --- | --- |
| **Backend API** | ASP.NET Core Web API (`.NET 9`), Swagger / Swashbuckle |
| **ORM & ADO.NET** | Entity Framework Core 9 (`Pomelo.EntityFrameworkCore.MySql`) + **ADO.NET thuần (`MySqlConnector`)**: `MySqlConnection`, `MySqlCommand`, `MySqlParameter`, `MySqlDataReader`, `MySqlDataAdapter` + `DataTable`, `MySqlTransaction` |
| **Database** | MariaDB 10.11 / MySQL (XAMPP), 3 Stored Procedures tự cài qua Migration & file `.sql` |
| **Bảo mật** | JWT Bearer Authentication (HS256), `IPasswordHasher<User>`, kiểm tra hiệu lực phiên theo DB, phân quyền RBAC 3 lớp |
| **Desktop Client** | Windows Forms (`.NET 9 Windows`), giao diện **Organic Biophilic** 1 cửa sổ duy nhất (`FormMainShell`) |
| **Console Lab** | `Lab05_Tiet1_AdoNet` (`.NET 9`) thực hành Tiết 1 (Scalar, NonQuery, DataReader) & Tiết 4 (ACID Rollback) |

---

## Nội dung Buổi 5 (ADO.NET, Stored Procedure & ACID Transaction)

Dự án dùng MySQL/MariaDB (XAMPP) nên toàn bộ các đối tượng ADO.NET trong bài giảng Buổi 5 được triển khai tương đương 1-1 qua **`MySqlConnector`**:

| Tiết | Hạng mục triển khai | Thành phần / Endpoint |
| --- | --- | --- |
| **Tiết 1** | 3 bài tập ADO.NET căn bản (`ExecuteScalar`, `ExecuteNonQuery` + `MySqlParameter`, `MySqlDataReader`) | `Lab05_Tiet1_AdoNet/Exercises/Bai1..Bai3*.cs` & `Program.cs` |
| **Tiết 2** | Tra cứu Barcode Connected Mode (`MySqlDataReader`), tải đệm Disconnected Mode (`DataTable` + `MySqlDataAdapter`), lọc tồn thấp & đếm SP theo danh mục | `AdoProductController` (`/api/ado-products/barcode/{barcode}`, `/disconnected-cache`, `/filter-stock`, `/count-by-category`) |
| **Tiết 3** | 3 Stored Procedures (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`) gọi bằng `CommandType.StoredProcedure` | `ReportsController` (`/api/reports/revenue-by-cashier`, `/revenue-by-date-range`, `/top5-selling-products`) + migration `AddBuoi5StoredProceduresAndOrders` + `Data/Sql/Buoi05_StoredProcedures.sql` |
| **Tiết 4** | Mô phỏng chuẩn ACID & kiểm chứng `MySqlTransaction.Rollback()` khi sản phẩm thứ 2 hết kho | `Lab05_Tiet1_AdoNet/Exercises/Bai4_MoPhongTransaction_Rollback.cs` |
| **Tiết 5** | Thanh toán POS đa bảng (tạo `Orders` -> lưu `OrderDetails` -> trừ tồn `Products` -> cộng điểm `Customers`) & **Bài tập mở rộng** Hủy hóa đơn hoàn kho bọc trong `MySqlTransaction` | `CheckoutController` (`POST /api/checkout`, `DELETE /api/checkout/cancel/{orderId}`) tích hợp thẳng vào `FormPOS` & `FormOrders` |

---

## Kiến trúc FormMainShell & Danh sách Form con động

Ứng dụng WinForms áp dụng kiến trúc **Single-Form Shell (`FormMainShell`)** toàn phần trong **một cửa sổ duy nhất**: màn hình đăng nhập (`FormLogin`), 6 phân hệ chính, các màn hình nội tuyến và thanh thông báo/xác nhận đều hiển thị trực tiếp bên trong `FormMainShell` (sử dụng cơ chế đóng băng redraw `UiTheme.FreezeRedraw` chống bể hình khi chuyển màn hình). Giao diện xây dựng theo hệ thống thiết kế **Organic Biophilic (`UiTheme`, `UiVectorIcons`, `UiControls`)**.

### Danh sách các Form con động

| Form con | Mục đích & chức năng chính | Vai trò truy cập |
| --- | --- | --- |
| `FormPOS` | Bán hàng tại quầy: quét mã vạch qua **ADO.NET `GET /api/ado-products/barcode/{barcode}`**, giỏ hàng (`dgvCart`), tìm khách theo SĐT, tính tiền thừa, thanh toán chuẩn ACID qua **`POST /api/checkout`** (`F9`) và xem lịch sử hóa đơn (`FormOrders`) | `Admin`, `Cashier` |
| `FormCategoryManagement` | Quản lý danh mục nhóm hàng: xem, tìm, thêm, sửa (`Admin`, `Warehouse`), xóa (`Admin`) | `Admin`, `Warehouse` |
| `FormProductManagement` | Quản lý sản phẩm & tồn kho: xem, tìm, lọc nhóm hàng, thêm/sửa (`Warehouse` ẩn ô đổi giá SP đã có), điều chỉnh tồn kho (`Admin`, `Warehouse`), xóa (`Admin`) | `Admin`, `Warehouse` |
| `FormCustomerManagement` | Quản lý khách hàng thành viên: xem, tìm, thêm mới & sửa thông tin liên hệ (`Cashier` ẩn ô điểm/hạng thẻ & nút xóa), sửa điểm/hạng thẻ & xóa (`Admin`) | `Admin`, `Cashier` |
| `FormQuickReport` | Báo cáo 3 tab: **(1) Tổng quan ngày** (3 `KpiStatCard` + chi tiết đơn), **(2) Doanh thu thu ngân (Stored Procedure)** (`sp_GetRevenueByCashier` & `sp_GetRevenueByDateRange`), **(3) Top 5 bán chạy & Cảnh báo tồn thấp** (`sp_GetTop5SellingProducts` & ADO.NET `filter-stock`) | `Admin` |
| `FormUserManagement` | Quản trị tài khoản & phân quyền: xem, tìm, tạo tài khoản, đổi vai trò/mật khẩu, khóa/mở khóa, xóa | `Admin` |
| `FormOrders` / `FormOrderDetails` / `FormCheckout` | Lịch sử & chi tiết hóa đơn mở nội tuyến từ `FormPOS`; nút **Hủy hóa đơn** (`Admin`) gọi **`DELETE /api/checkout/cancel/{orderId}`** hoàn kho & thu hồi điểm | `Admin`, `Cashier` |

---

## Cấu trúc thư mục

```text
LTUD/
├── Mini-SuperMarket-NguyenThanhNhan.sln
├── Lab05_Tiet1_AdoNet/           # Console App thực hành ADO.NET (Tiết 1 & Tiết 4)
│   ├── Program.cs                # Menu chọn Bài 1, 2, 3, 4 (hỗ trợ tham số dòng lệnh)
│   └── Exercises/
│       ├── Bai1_DemSanPham_Scalar.cs
│       ├── Bai2_CapNhatTonKho_NonQuery.cs
│       ├── Bai3_DocDanhSach_DataReader.cs
│       └── Bai4_MoPhongTransaction_Rollback.cs
├── MiniSupermarket.API/          # ASP.NET Core Web API (EF Core + ADO.NET MySqlConnector)
│   ├── Controllers/              # Auth, Categories, Customers, Products, Orders, OrderDetails, Users
│   │                             # + AdoProductController, ReportsController, CheckoutController
│   ├── Data/                     # SupermarketDbContext, SeedData, Migrations & Sql/Buoi05_StoredProcedures.sql
│   ├── Models/                   # Entities, ManagementRequests/Responses, CashierRevenueDto, CheckoutDtos
│   ├── Swagger/                  # AccessOperationFilter hiển thị quyền truy cập & ổ khóa Bearer
│   └── Program.cs                # DI, EF Core MySQL, JWT Bearer, Swagger
└── MiniSupermarket.WinForms/     # Ứng dụng Desktop WinForms (1 cửa sổ duy nhất)
    ├── Program.cs                # Khởi chạy duy nhất FormMainShell
    ├── UiTheme.cs / UiControls.cs / UiVectorIcons.cs
    ├── SessionManager.cs         # Lưu JWT, CurrentUsername, CurrentRole & ApiClientService
    ├── FormLogin.cs              # Đăng nhập nhúng trong FormMainShell
    ├── FormMainShell.cs          # Khung Shell chính, OpenChildForm, RBAC & thông báo nội tuyến
    ├── FormPOS.cs                # Quầy POS (gọi ADO.NET barcode & ACID checkout)
    ├── FormQuickReport.cs        # Báo cáo KPI + Stored Procedure (Doanh thu thu ngân, Top 5) + Tồn thấp
    └── FormCategoryManagement.cs / FormProductManagement.cs / FormCustomerManagement.cs / FormUserManagement.cs / FormOrders.cs
```

---

## Cơ sở dữ liệu & Dữ liệu mẫu

Các migration tạo **6 bảng** (`utf8mb4` / `utf8mb4_unicode_ci`) và nạp sẵn **15 bản ghi mẫu cho mỗi bảng**. Migration `AddBuoi5StoredProceduresAndOrders` phân bổ 15 hóa đơn mẫu cho đủ **5 thu ngân (`cashier01`–`cashier05`)** và tự động tạo 3 Stored Procedures:

- `sp_GetRevenueByCashier()` — Tổng hợp số hóa đơn, doanh thu và điểm thưởng theo thu ngân (`GROUP BY CashierUsername`).
- `sp_GetRevenueByDateRange(FromDate, ToDate)` — Tổng hợp doanh thu thu ngân theo khoảng thời gian.
- `sp_GetTop5SellingProducts()` — Top 5 mặt hàng có tổng số lượng bán cao nhất.

---

## Hướng dẫn cài đặt & chạy trên Windows

### 1. Yêu cầu môi trường
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- **XAMPP** (bật dịch vụ **MySQL / MariaDB 10.11**; bật thêm **Apache** nếu xem bằng phpMyAdmin)
- **Visual Studio 2022** hoặc `.NET CLI`

### 2. Khởi động MySQL & áp dụng Migration (gồm Stored Procedures)
Chạy tại thư mục gốc chứa file `.sln`:

```powershell
dotnet tool restore
dotnet ef database update --project MiniSupermarket.API
dotnet build Mini-SuperMarket-NguyenThanhNhan.sln
```

Nếu Windows chưa tin cậy chứng chỉ HTTPS phát triển cục bộ:

```powershell
dotnet dev-certs https --trust
```

### 3. Khởi chạy
- **API & WinForms (Visual Studio):** Mở `Mini-SuperMarket-NguyenThanhNhan.sln`, đặt **Multiple startup projects** cho `MiniSupermarket.API` (profile `https`) và `MiniSupermarket.WinForms`, rồi nhấn **F5**.
- **Console App thực hành Tiết 1 & Tiết 4:**
  ```powershell
  dotnet run --project Lab05_Tiet1_AdoNet
  ```
- **Swagger UI:** [https://localhost:7123/swagger](https://localhost:7123/swagger)

---

## Tài khoản thực hành & Xác thực JWT

Tất cả 15 tài khoản mẫu dùng mật khẩu **`123456`**:

| Vai trò (`Role`) | Danh sách Username |
| --- | --- |
| `Admin` | `admin01`, `admin02`, `admin_backup`, `supervisor` |
| `Cashier` | `cashier01`, `cashier02`, `cashier03`, `cashier04`, `cashier05`, `cashier06` |
| `Warehouse` | `ware01`, `ware02`, `ware03`, `ware04`, `ware05` |

---

## Bảng phân quyền 3 vai trò (Admin / Cashier / Warehouse)

Hệ thống áp dụng **phân quyền đa lớp (Defense-in-Depth)** theo nguyên tắc *"có quyền gì hiện đúng nút/ô nhập đó, không có quyền ẩn hoàn toàn"* và khóa chặt tại Web API:

| Vai trò (`Role`) | Form mặc định | Các phân hệ & quyền được phép | Quyền hạn bị ngăn chặn |
| --- | --- | --- | --- |
| **Admin** | `FormCategoryManagement` | Đủ 6 nút Sidebar: `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport` (gồm Stored Procedures), `FormUserManagement` | Bảo vệ tài khoản quản trị gốc (`UserId = 1`) & tài khoản đang đăng nhập |
| **Cashier** | `FormPOS` | 2 nút Sidebar: `FormPOS` (bán hàng ACID, xem đơn của mình) & `FormCustomerManagement` (xem, tìm, thêm mới `0` điểm/`Chuẩn`, sửa tên/SĐT/địa chỉ) | Hủy hóa đơn, sửa tay điểm/hạng thẻ, xóa khách hàng, quản lý danh mục/kho, sửa giá, xem báo cáo doanh thu, quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | 2 nút Sidebar: `FormProductManagement` (xem, tìm, lọc, thêm, sửa thông tin, điều chỉnh tồn) & `FormCategoryManagement` (xem, tìm, thêm, sửa) | Đổi giá bán sản phẩm đã có (`403`), xóa danh mục/sản phẩm, bán hàng POS, quản lý khách hàng, xem báo cáo, quản trị tài khoản |

---

## Danh sách API & Kịch bản kiểm thử ACID

### Các Endpoint ADO.NET mới (Buổi 5)

| Endpoint | Quyền | Kỹ thuật ADO.NET |
| --- | --- | --- |
| `GET /api/ado-products/barcode/{barcode}` | `Admin, Cashier, Warehouse` | Connected Mode (`MySqlDataReader`) tra cứu nhanh |
| `GET /api/ado-products/disconnected-cache` | `Admin, Cashier, Warehouse` | Disconnected Mode (`MySqlDataAdapter.Fill(DataTable)`) |
| `GET /api/ado-products/filter-stock?minStock=50` | `Admin, Warehouse` | Connected Mode (`MySqlDataReader`) lọc tồn thấp |
| `GET /api/ado-products/count-by-category` | `Admin, Cashier, Warehouse` | Disconnected Mode (`DataTable`) đếm SP theo nhóm |
| `GET /api/reports/revenue-by-cashier` | `Admin` | Stored Procedure `sp_GetRevenueByCashier` |
| `GET /api/reports/revenue-by-date-range?fromDate=...&toDate=...` | `Admin` | Stored Procedure `sp_GetRevenueByDateRange` |
| `GET /api/reports/top5-selling-products` | `Admin` | Stored Procedure `sp_GetTop5SellingProducts` |
| `POST /api/checkout` | `Admin, Cashier` | `MySqlTransaction` ACID 4 bước (Orders, OrderDetails, trừ tồn, cộng điểm) |
| `DELETE /api/checkout/cancel/{orderId}` | `Admin` | `MySqlTransaction` ACID hủy đơn, hoàn kho & khấu trừ điểm |

### Kịch bản kiểm thử ACID trên Swagger (sau khi Authorize JWT `admin01` / `cashier01`)
1. **Kịch bản 1 — Commit thành công (`200 OK`):** Gửi `POST /api/checkout` với `customerId = 1` và các sản phẩm đủ tồn kho → tạo `Orders`, thêm `OrderDetails`, trừ `Products.StockQuantity` và cộng `Customers.RewardPoints`.
2. **Kịch bản 2 — Rollback an toàn (`400 BadRequest`):** Gửi `POST /api/checkout` gồm SP #1 (`quantity = 1`) và SP #2 (`quantity = 999`, vượt tồn) → API báo lỗi tồn kho, kích hoạt `Rollback()`, không sinh hóa đơn rác và tồn kho SP #1 giữ nguyên.
3. **Kịch bản 3 — Hủy hóa đơn hoàn kho (`200 OK` với `Admin`, `403` với `Cashier`):** Gọi `DELETE /api/checkout/cancel/{orderId}` → cộng lại tồn kho, khấu trừ điểm thưởng và xóa sạch `OrderDetails` + `Orders`.

---

## Tác giả

- **Họ tên sinh viên:** Nguyễn Thành Nhân
- **Mã sinh viên:** `2124110299`
- **Lớp học phần:** `CCQ2411G`

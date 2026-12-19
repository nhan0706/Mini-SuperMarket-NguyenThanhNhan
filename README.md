# Siêu thị Mini Tổng hợp Đời Sống Xanh

Hệ thống quản lý bán hàng và tồn kho cho siêu thị mini gồm **ASP.NET Core Web API (.NET 9)** kết hợp **Entity Framework Core Code First** (MySQL/MariaDB qua XAMPP) và ứng dụng desktop **Windows Forms** theo kiến trúc **Single-Form Shell (`FormMainShell`)**.

- **Môn học:** Lập trình Ứng dụng .NET Core (`229162`)
- **Bài thực hành:** Buổi 4 — Thiết kế kiến trúc giao diện WinForms Shell (`Sidebar` & `Main Workspace`) và điều hướng phân quyền (`Admin` / `Cashier` / `Warehouse`)
- **Nhánh:** `buoi_04`

---

## Mục lục

- [Kiến trúc & Công nghệ](#kiến-trúc--công-nghệ)
- [Kiến trúc FormMainShell & Danh sách Form con động](#kiến-trúc-formmainshell--danh-sách-form-con-động)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Cơ sở dữ liệu & Dữ liệu mẫu](#cơ-sở-dữ-liệu--dữ-liệu-mẫu)
- [Hướng dẫn cài đặt & chạy trên Windows](#hướng-dẫn-cài-đặt--chạy-trên-windows)
- [Tài khoản thực hành & Xác thực JWT](#tài-khoản-thực-hành--xác-thực-jwt)
- [Bảng phân quyền 3 vai trò (Admin / Cashier / Warehouse)](#bảng-phân-quyền-3-vai-trò-admin--cashier--warehouse)
- [Danh sách API & Quy tắc nghiệp vụ](#danh-sách-api--quy-tắc-nghiệp-vụ)
- [Tác giả](#tác-giả)

---

## Kiến trúc & Công nghệ

| Thành phần | Công nghệ sử dụng |
| --- | --- |
| **Backend API** | ASP.NET Core Web API (`.NET 9`), Swagger / Swashbuckle |
| **ORM & Database** | Entity Framework Core 9 (`Pomelo.EntityFrameworkCore.MySql`), MariaDB 10.11 / MySQL (XAMPP) |
| **Bảo mật** | JWT Bearer Authentication (HS256), `IPasswordHasher<User>`, kiểm tra hiệu lực phiên theo DB |
| **Desktop Client** | Windows Forms (`.NET 9 Windows`), giao tiếp API qua HTTPS với `HttpClient` & JWT |

---

## Kiến trúc FormMainShell & Danh sách Form con động

Ứng dụng WinForms áp dụng kiến trúc **Single-Form Shell (`FormMainShell`)** toàn phần trong **một cửa sổ duy nhất**: màn hình đăng nhập (`FormLogin`), 6 phân hệ chính, các màn hình nội tuyến và thanh thông báo/xác nhận đều hiển thị trực tiếp bên trong `FormMainShell` (không bật cửa sổ popup rời rạc). Giao diện sử dụng hệ thống thiết kế **Organic Biophilic (`UiTheme`, `UiVectorIcons`, `UiControls`)** với bảng màu xanh ngọc lục bảo chuẩn tương phản WCAG AA, thẻ bo góc `RoundedCard`, biểu tượng vector GDI+ (không dùng emoji) và `KpiStatCard`.

### Bố cục khung `FormMainShell`

- **Trạng thái chưa đăng nhập:** `FormLogin` (bố cục 2 cột thương hiệu Đời Sống Xanh + thẻ đăng nhập có nút điền nhanh tài khoản mẫu) được nhúng tràn khung vào `panelMainContent`.
- **`panelSidebar` (bên trái, `Width = 240`, nền xanh rừng đậm `#0F201E`):**
  - Logo vector lá Đời Sống Xanh (`MiniMart POS`)
  - 6 nút điều hướng `SidebarNavButton` kèm biểu tượng vector và thanh chỉ báo active (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`, `btnUserManage`)
  - `panelUserFooter` ở đáy sidebar chứa nút `btnLogout` (xác nhận nội tuyến, xóa `SessionManager` và quay về `FormLogin` ngay trong cùng cửa sổ)
- **`panelTopHeader` (phía trên, `Height = 64`, nền trắng):**
  - `lblTitle`: Đồng bộ tiêu đề màn hình nghiệp vụ đang mở
  - `lblUserInfo` & nhãn vai trò (`roleBadge`): Hiển thị tên nhân viên và vai trò màu ngữ nghĩa (`Admin` / `Cashier` / `Warehouse`)
  - `btnBack`: Hiện khi mở màn hình con nội tuyến (`OpenInlineAsync`, ví dụ nhập liệu hoặc lịch sử hóa đơn)
- **`panelMainContent` (`Dock = Fill`, nền `#F3F7F5`):** Vùng chứa nhúng động toàn bộ Form con nghiệp vụ.

### Danh sách các Form con động

| Form con | Mục đích & chức năng chính | Vai trò truy cập |
| --- | --- | --- |
| `FormPOS` | Bán hàng tại quầy: quét mã vạch (Enter) / chọn nhanh sản phẩm, giỏ hàng (`dgvCart`), tìm khách hàng theo SĐT, tính tiền thừa, thanh toán (`F9`), hủy giỏ và xem lịch sử hóa đơn (`FormOrders`) | `Admin`, `Cashier` |
| `FormCategoryManagement` | Quản lý danh mục nhóm hàng: xem, tìm, thêm, sửa (`Admin`, `Warehouse`), xóa (`Admin`) | `Admin`, `Warehouse` |
| `FormProductManagement` | Quản lý sản phẩm & tồn kho: xem, tìm, lọc nhóm hàng, thêm/sửa (`Warehouse` không sửa giá SP đã có), điều chỉnh tồn kho (`Admin`, `Warehouse`), xóa (`Admin`) | `Admin`, `Warehouse` |
| `FormCustomerManagement` | Quản lý khách hàng thành viên: xem, tìm, thêm mới & sửa thông tin liên hệ (`Cashier` khóa điểm/hạng thẻ), sửa điểm/hạng thẻ & xóa (`Admin`) | `Admin`, `Cashier` |
| `FormQuickReport` | Báo cáo doanh thu nhanh theo ngày (`DateTimePicker`): hiển thị 3 thẻ KPI (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) | `Admin` |
| `FormUserManagement` | Quản trị tài khoản & phân quyền: xem, tìm, tạo tài khoản, đổi vai trò/mật khẩu, khóa/mở khóa, xóa | `Admin` |
| `FormOrders` / `FormOrderDetails` / `FormCheckout` | Các màn hình hóa đơn, chi tiết hóa đơn và thanh toán mở nội tuyến từ `FormPOS` | `Admin`, `Cashier` |

---

## Cấu trúc thư mục

```text
LTUD/
├── Mini-SuperMarket-NguyenThanhNhan.sln
├── MiniSupermarket.API/          # ASP.NET Core Web API & EF Core Code First
│   ├── Controllers/              # Auth, Categories, Customers, Products, Orders, OrderDetails, Users
│   ├── Data/                     # SupermarketDbContext, SupermarketSeedData, OrderQueries, Migrations
│   ├── Models/                   # Thực thể và DTO request/response (kèm Data Annotations)
│   ├── Swagger/                  # AccessOperationFilter hiển thị quyền truy cập & ổ khóa Bearer
│   ├── appsettings.json          # Cấu hình chuỗi kết nối mặc định
│   └── Program.cs                # Cấu hình DI, EF Core, JWT Bearer, Swagger
└── MiniSupermarket.WinForms/     # Ứng dụng Desktop WinForms (Single-Form Shell)
    ├── Program.cs                # Khởi chạy duy nhất một cửa sổ FormMainShell
    ├── UiTheme.cs / UiControls.cs / UiVectorIcons.cs  # Design System Organic Biophilic & vector icons
    ├── SessionManager.cs         # Lưu JwtToken, CurrentUsername, CurrentRole & ApiClientService
    ├── FormLogin.cs              # Màn hình đăng nhập nhúng trong FormMainShell
    ├── FormMainShell.cs          # Khung Shell chính, OpenChildForm, RBAC 2 lớp & xác nhận nội tuyến
    ├── FormPOS.cs                # Màn hình quầy bán hàng POS
    ├── FormQuickReport.cs        # Màn hình báo cáo doanh thu nhanh (KPI theo ngày)
    ├── FormCategoryManagement.cs # Quản lý nhóm hàng
    ├── FormProductManagement.cs  # Quản lý sản phẩm, lọc nhóm hàng & điều chỉnh tồn kho
    ├── FormCustomerManagement.cs # Quản lý khách hàng thành viên
    ├── FormUserManagement.cs     # Quản lý tài khoản nhân viên
    └── FormOrders.cs / FormOrderDetails.cs / FormCheckout.cs
```

---

## Cơ sở dữ liệu & Dữ liệu mẫu

Các migration tạo **6 bảng** (`utf8mb4` / `utf8mb4_unicode_ci`) và nạp sẵn **15 bản ghi mẫu cho mỗi bảng**. Migration `UpdateBuoi4SeedUsers` cập nhật bộ 15 tài khoản phân quyền cho Buổi 4.

| Bảng | Số bản ghi mẫu | Mô tả & ràng buộc chính |
| --- | ---: | --- |
| `Users` | 15 | Tài khoản nhân viên, `Username` duy nhất, `Role` (`Admin`/`Cashier`/`Warehouse`), `PasswordHash`, `IsActive` |
| `Categories` | 15 | Nhóm hàng Đời Sống Xanh, `CategoryName` duy nhất, mô tả |
| `Products` | 15 | `Barcode` duy nhất, tên sản phẩm, `Price >= 0`, `StockQuantity >= 0`, FK `CategoryId` (`Restrict`) |
| `Customers` | 15 | Khách hàng, `PhoneNumber` duy nhất (`0\d{9}`), địa chỉ, `MembershipRank`, `RewardPoints` (`0–1.000.000`) |
| `Orders` | 15 | Hóa đơn (dữ liệu mẫu ngày `01/10/2026`), `OrderCode` duy nhất, `TotalItems`, `FinalAmount`, `RewardPoints`, FK `CustomerId` & `CashierUsername` |
| `OrderDetails` | 15 | Chi tiết dòng hóa đơn: sản phẩm, `UnitPrice` lúc bán, `Quantity > 0`, `LineTotal` |

---

## Hướng dẫn cài đặt & chạy trên Windows

### 1. Yêu cầu môi trường
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- **XAMPP** (dịch vụ **MySQL / MariaDB 10.11**; bật thêm **Apache** nếu dùng phpMyAdmin)
- **Visual Studio 2022** (hoặc `.NET CLI`)

### 2. Khởi động MySQL & áp dụng Migration
1. Mở **XAMPP Control Panel** và bấm **Start** cho **MySQL**.
2. Mặc định `MiniSupermarket.API/appsettings.json` kết nối `127.0.0.1:3306`, DB `MiniSupermarketDb`, user `root`, mật khẩu trống (ghi đè qua biến `ConnectionStrings__Supermarket` hoặc User Secrets nếu cần).
3. Chạy tại thư mục gốc chứa file `.sln`:

```powershell
dotnet tool restore
dotnet ef database update --project MiniSupermarket.API
dotnet build Mini-SuperMarket-NguyenThanhNhan.sln
```

Nếu Windows chưa tin cậy chứng chỉ HTTPS phát triển cục bộ:

```powershell
dotnet dev-certs https --trust
```

### 3. Khởi chạy ứng dụng
- **Visual Studio:** Mở `Mini-SuperMarket-NguyenThanhNhan.sln`, đặt **Multiple startup projects** cho `MiniSupermarket.API` (profile `https`) và `MiniSupermarket.WinForms`, rồi nhấn **F5**.
- **.NET CLI:**
  ```powershell
  # Terminal 1: API (https://localhost:7123/swagger)
  dotnet run --project MiniSupermarket.API --launch-profile https

  # Terminal 2: WinForms Client
  dotnet run --project MiniSupermarket.WinForms
  ```

---

## Tài khoản thực hành & Xác thực JWT

Tất cả 15 tài khoản mẫu sử dụng mật khẩu ban đầu **`123456`**:

| STT | Username | Họ tên nhân viên | Vai trò (`Role`) | Phạm vi chức năng |
| ---: | --- | --- | --- | --- |
| 1 | `admin01` | Nguyễn Quản Trị | `Admin` | Toàn quyền toàn bộ hệ thống |
| 2 | `admin02` | Trần Giám Đốc | `Admin` | Toàn quyền toàn bộ hệ thống |
| 3 | `cashier01` | Lê Thu Ngân | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 4 | `cashier02` | Phạm Bán Hàng | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 5 | `cashier03` | Hoàng Thu Ngân | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 6 | `cashier04` | Vũ Thị Quầy | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 7 | `cashier05` | Đỗ Bán Lẻ | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 8 | `ware01` | Ngô Quản Kho | `Warehouse` | Danh mục, Sản phẩm, Điều chỉnh tồn kho |
| 9 | `ware02` | Bùi Kiểm Kê | `Warehouse` | Danh mục, Sản phẩm, Điều chỉnh tồn kho |
| 10 | `ware03` | Dương Thủ Kho | `Warehouse` | Danh mục, Sản phẩm, Điều chỉnh tồn kho |
| 11 | `ware04` | Lý Nhập Hàng | `Warehouse` | Danh mục, Sản phẩm, Điều chỉnh tồn kho |
| 12 | `admin_backup` | Đặng Hỗ Trợ | `Admin` | Toàn quyền toàn bộ hệ thống |
| 13 | `cashier06` | Hồ Ca Chiều | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 14 | `ware05` | Trương Vận Chuyển | `Warehouse` | Danh mục, Sản phẩm, Điều chỉnh tồn kho |
| 15 | `supervisor` | Mai Giám Sát | `Admin` | Toàn quyền toàn bộ hệ thống |

**Lưu ý JWT:** `POST /api/auth/login` cấp JWT có thời hạn **2 giờ**. Mỗi request đều được đối chiếu lại `IsActive`, `Username`, `Role` và phiên bản mật khẩu với CSDL; khi đổi vai trò, đổi mật khẩu hoặc khóa tài khoản, token cũ mất hiệu lực ngay.

---

## Bảng phân quyền 3 vai trò (Admin / Cashier / Warehouse)

Hệ thống áp dụng **phân quyền đa lớp (Defense-in-Depth)**: ẩn nút điều hướng trên Sidebar (`ApplyRolePermissions`), kiểm tra lại quyền ngay trong sự kiện click của `FormMainShell`, và bảo vệ bằng `[Authorize(Roles = ...)]` tại Web API.

| Vai trò (`Role`) | Form khởi chạy mặc định | Các nút & Form con được phép mở | Quyền hạn bị ngăn chặn |
| --- | --- | --- | --- |
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` (hiển thị đủ 6 nút Sidebar) | Không bị chặn (Toàn quyền hệ thống; bảo vệ tài khoản quản trị gốc & tài khoản đang đăng nhập) |
| **Cashier** | `FormPOS` | `FormPOS` *(bán hàng, xem hóa đơn của mình)*, `FormCustomerManagement` *(xem, tìm, thêm mới & sửa thông tin liên hệ)* (chỉ hiển thị 2 nút: **Bán hàng (POS)** & **Quản lý Khách hàng**) | Hủy hóa đơn, sửa tay điểm thưởng/hạng thẻ, xóa khách hàng, quản lý danh mục/sản phẩm/kho, sửa giá bán, xem báo cáo doanh thu, quản lý tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement` *(xem, lọc, thêm, sửa thông tin, điều chỉnh tồn)*, `FormCategoryManagement` *(xem, tìm, thêm, sửa)* (chỉ hiển thị 2 nút: **Quản lý Danh mục** & **Quản lý Sản phẩm**) | Sửa giá bán sản phẩm đã có, xóa danh mục/sản phẩm, bán hàng POS, quản lý khách hàng, xem báo cáo doanh thu, tạo/quản lý tài khoản |

---

## Danh sách API & Quy tắc nghiệp vụ

| Phân hệ / Endpoint | `Admin` | `Cashier` | `Warehouse` |
| --- | --- | --- | --- |
| **Xác thực** `/api/auth/login` | Công khai | Công khai | Công khai |
| **Nhóm hàng** `/api/categories` | Xem, tìm, thêm, sửa, xóa | Xem, tìm | Xem, tìm, thêm, sửa |
| **Khách hàng** `/api/customers`, `/api/customers/phone/{phone}` | Xem, tìm, thêm, sửa (kể cả điểm/hạng thẻ), xóa | Xem, tìm, thêm mới (`0` điểm, `Chuẩn`), sửa tên/SĐT/địa chỉ | — |
| **Sản phẩm** `/api/products`, `/api/products/barcode/{barcode}` | Xem, tìm, thêm, sửa (kể cả giá bán), điều chỉnh tồn, xóa | Xem, tìm *(phục vụ POS)* | Xem, tìm, thêm, sửa thông tin *(khóa đổi giá)*, điều chỉnh tồn |
| **Hóa đơn** `/api/orders` | Xem tất cả, lập, hủy | Lập và xem hóa đơn của mình | — |
| **Báo cáo nhanh** `/api/orders/quick-report?date=...` | Xem thống kê KPI theo ngày | — | — |
| **Chi tiết hóa đơn** `/api/order-details` | Xem tất cả | Xem chi tiết hóa đơn của mình | — |
| **Nhân viên** `/api/users` | Xem, tìm, thêm, sửa, đổi mật khẩu, khóa, xóa | — | — |

- **Lập hóa đơn (`POST /api/orders`):** Định giá theo giá bán hiện hành, trừ tồn kho và cộng **1 điểm cho mỗi 10.000 đồng** trong cùng một transaction (`IsolationLevel.ReadCommitted`), hỗ trợ `requestId` (`Guid`) chống tạo trùng khi gửi lại giao dịch.
- **Hủy hóa đơn (`POST /api/orders/{id}/cancel`):** Chỉ `Admin` thực hiện; hoàn tồn kho, thu hồi điểm tích lũy và xóa hóa đơn cùng chi tiết trong một transaction.
- **Toàn vẹn dữ liệu:** Xóa bản ghi đang được tham chiếu hoặc trùng khóa duy nhất trả `409 Conflict`; tài khoản quản trị gốc (`UserId = 1`) và tài khoản đang đăng nhập được bảo vệ.

---

## Tác giả

- **Họ tên sinh viên:** Nguyễn Thành Nhân
- **Mã sinh viên:** `2124110299`
- **Lớp học phần:** `CCQ2411G`

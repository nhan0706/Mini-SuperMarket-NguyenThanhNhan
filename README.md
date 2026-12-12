# Siêu thị Mini Tổng hợp Đời Sống Xanh

Hệ thống quản lý bán hàng và kho cho siêu thị mini gồm **ASP.NET Core Web API (.NET 9)** kết hợp **Entity Framework Core Code First** (MySQL/MariaDB qua XAMPP) và ứng dụng desktop **Windows Forms**.

- **Môn học:** Lập trình Ứng dụng .NET Core (`229162`)
- **Bài thực hành:** Buổi 3 — Entity Framework Core Code First và MySQL qua XAMPP
- **Nhánh:** `buoi_03`

---

## Mục lục

- [Kiến trúc & Công nghệ](#kiến-trúc--công-nghệ)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Cơ sở dữ liệu & Dữ liệu mẫu](#cơ-sở-dữ-liệu--dữ-liệu-mẫu)
- [Hướng dẫn cài đặt & chạy trên Windows](#hướng-dẫn-cài-đặt--chạy-trên-windows)
- [Tài khoản thực hành & Xác thực JWT](#tài-khoản-thực-hành--xác-thực-jwt)
- [Phân quyền & Danh sách API](#phân-quyền--danh-sách-api)
- [Quy tắc nghiệp vụ chính](#quy-tắc-nghiệp-vụ-chính)
- [Tác giả](#tác-giả)

---

## Kiến trúc & Công nghệ

| Thành phần | Công nghệ sử dụng |
| --- | --- |
| **Backend API** | ASP.NET Core Web API (`.NET 9`), Swagger / Swashbuckle |
| **ORM & Database** | Entity Framework Core 9 (`Pomelo.EntityFrameworkCore.MySql`), MariaDB 10.11 / MySQL (XAMPP) |
| **Bảo mật** | JWT Bearer Authentication (HS256), `IPasswordHasher<User>`, kiểm tra hiệu lực phiên theo DB |
| **Desktop Client** | Windows Forms (`.NET 9 Windows`), giao tiếp API qua HTTPS với `HttpClient` & JWT |

**Giao diện WinForms (`Form1`)** gom đăng nhập (`FormLogin`), thanh điều hướng 6 phân hệ bên trái và các màn hình thao tác vào chung một cửa sổ:
- Chuyển phân hệ bằng menu bên trái (tự động khóa/mở theo vai trò người dùng).
- Dùng nút **Quay lại** để trở về màn hình danh sách khi đang nhập liệu hoặc xem chi tiết/lập hóa đơn.

---

## Cấu trúc thư mục

```text
LTUD/
├── Mini-SuperMarket-NguyenThanhNhan.sln
├── MiniSupermarket.API/          # ASP.NET Core Web API & EF Core Code First
│   ├── Controllers/              # Auth, Categories, Customers, Products, Orders, OrderDetails, Users
│   ├── Data/                     # SupermarketDbContext, SeedData, OrderQueries, SessionIdentity, Migrations
│   ├── Models/                   # Thực thể và DTO request/response (kèm Data Annotations)
│   ├── Swagger/                  # AccessOperationFilter hiển thị quyền truy cập & ổ khóa Bearer
│   ├── appsettings.json          # Cấu hình chuỗi kết nối mặc định
│   └── Program.cs                # Cấu hình DI, EF Core, JWT Bearer, Swagger
└── MiniSupermarket.WinForms/     # Ứng dụng Desktop WinForms
    ├── Form1.cs                  # Khung cửa sổ chính, điều hướng phân hệ & xác nhận inline
    ├── FormLogin.cs              # Màn hình đăng nhập
    ├── SessionManager.cs         # Lưu JWT/Role và ApiClientService gọi https://localhost:7123/api/
    └── Form*.cs                  # Các màn hình quản lý danh mục, khách hàng, sản phẩm, hóa đơn, nhân viên
```

---

## Cơ sở dữ liệu & Dữ liệu mẫu

Các migration tạo **6 bảng** (mã hóa `utf8mb4` / `utf8mb4_unicode_ci`) và nạp sẵn **15 bản ghi mẫu cho mỗi bảng**. Migration `AlignSchemaWithSample` đồng bộ cấu trúc cột theo dữ liệu mẫu (chuyển giá bán sang `Products.Price`).

| Bảng | Số bản ghi mẫu | Mô tả & ràng buộc chính |
| --- | ---: | --- |
| `Users` | 15 | Tài khoản nhân viên, `Username` duy nhất, `Role`, mật khẩu băm (`PasswordHash`), `IsActive` |
| `Categories` | 15 | Nhóm hàng, `CategoryName` duy nhất, mô tả |
| `Products` | 15 | `Barcode` duy nhất, tên sản phẩm, `Price >= 0`, `StockQuantity >= 0`, khóa ngoại `CategoryId` (`Restrict`) |
| `Customers` | 15 | Khách hàng, `PhoneNumber` duy nhất (`0\d{9}`), địa chỉ, `MembershipRank`, `RewardPoints` (`0–1.000.000`) |
| `Orders` | 15 | Hóa đơn, `OrderCode` duy nhất, `TotalItems`, `FinalAmount`, `RewardPoints`, FK `CustomerId` và `CashierUsername` (`Restrict`) |
| `OrderDetails` | 15 | Chi tiết từng dòng hóa đơn: sản phẩm, `UnitPrice` tại thời điểm bán, `Quantity > 0`, `LineTotal` |

---

## Hướng dẫn cài đặt & chạy trên Windows

### 1. Yêu cầu môi trường
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- **XAMPP** (dịch vụ **MySQL / MariaDB 10.11**; bật thêm **Apache** nếu muốn quản trị qua phpMyAdmin)
- **Visual Studio 2022** (hoặc chạy trực tiếp bằng `.NET CLI`)

### 2. Khởi động MySQL & cấu hình kết nối
1. Mở **XAMPP Control Panel** và bấm **Start** cho **MySQL**.
2. Mặc định `MiniSupermarket.API/appsettings.json` kết nối đến:
   ```text
   Server=127.0.0.1;Port=3306;Database=MiniSupermarketDb;User ID=root;Password=;
   ```
3. Nếu máy dùng cổng, tài khoản hoặc mật khẩu khác, ghi đè chuỗi kết nối trước khi chạy migration/API bằng biến môi trường `ConnectionStrings__Supermarket` hoặc cấu hình **User Secrets** cho project `MiniSupermarket.API`:
   ```powershell
   $env:ConnectionStrings__Supermarket = "Server=127.0.0.1;Port=3306;Database=MiniSupermarketDb;User ID=root;Password=your_password;"
   ```

### 3. Khôi phục công cụ, tạo CSDL và build solution
Chạy tại thư mục gốc chứa file `.sln` (tài khoản MySQL cần có quyền tạo database và bảng cho lần đầu):

```powershell
dotnet tool restore
dotnet ef database update --project MiniSupermarket.API
dotnet build Mini-SuperMarket-NguyenThanhNhan.sln
```

Nếu Windows chưa tin cậy chứng chỉ HTTPS phát triển cục bộ, chạy thêm:

```powershell
dotnet dev-certs https --trust
```

### 4. Khởi chạy ứng dụng
- **Cách 1 — Visual Studio (Khuyên dùng):**
  1. Mở `Mini-SuperMarket-NguyenThanhNhan.sln`.
  2. Thiết lập **Multiple startup projects** cho cả `MiniSupermarket.API` (profile `https`) và `MiniSupermarket.WinForms`.
  3. Nhấn **F5** để khởi chạy.
- **Cách 2 — .NET CLI (2 cửa sổ PowerShell):**
  ```powershell
  # Terminal 1: Khởi chạy API (https://localhost:7123)
  dotnet run --project MiniSupermarket.API --launch-profile https

  # Terminal 2: Khởi chạy WinForms
  dotnet run --project MiniSupermarket.WinForms
  ```

- **Swagger UI:** [https://localhost:7123/swagger](https://localhost:7123/swagger)
- **Base URL mặc định của WinForms:** `https://localhost:7123/api/` (có thể đổi trong `MiniSupermarket.WinForms/SessionManager.cs` nếu thay đổi port).

---

## Tài khoản thực hành & Xác thực JWT

| Tên đăng nhập | Mật khẩu | Vai trò (`Role`) |
| --- | --- | --- |
| `admin` | `123456` | `Admin` |
| `cashier` | `123456` | `Cashier` |
| `nhanvien03` – `nhanvien15` (số lẻ) | `123456` | `Cashier` |
| `nhanvien04` – `nhanvien14` (số chẵn) | `123456` | `Warehouse` |

**Lưu ý khi dùng JWT trên Swagger / API:**
- Đăng nhập qua `POST /api/auth/login` để lấy `token` (thời hạn **2 giờ**), sau đó bấm **Authorize** trên Swagger UI và dán chuỗi token (không cần gõ tiền tố `Bearer`).
- Mỗi request đều được xác thực lại trạng thái `IsActive`, `Username`, `Role` và phiên bản mật khẩu (`SessionIdentity.VersionClaim`) với CSDL; khi đổi vai trò, đổi mật khẩu hoặc khóa tài khoản, token cũ sẽ mất hiệu lực ngay.
- Nếu không cấu hình `JwtSettings:Secret`, API tự sinh khóa ngẫu nhiên lúc khởi động, nên cần đăng nhập lại sau mỗi lần restart API.

---

## Phân quyền & Danh sách API

| Phân hệ / Endpoint | `Admin` | `Cashier` | `Warehouse` |
| --- | --- | --- | --- |
| **Nhóm hàng** `/api/categories` | Xem, tìm, thêm, sửa, xóa | Xem, tìm | Xem, tìm |
| **Khách hàng** `/api/customers` | Xem, tìm, thêm, sửa, xóa | Xem, tìm | — |
| **Sản phẩm** `/api/products` | Xem, tìm, thêm, sửa, xóa, điều chỉnh tồn | Xem, tìm | Xem, tìm, điều chỉnh tồn |
| **Hóa đơn** `/api/orders` | Xem tất cả, lập, hủy | Lập và xem hóa đơn của mình | — |
| **Chi tiết hóa đơn** `/api/order-details` | Xem tất cả | Xem chi tiết hóa đơn của mình | — |
| **Nhân viên** `/api/users` | Xem, tìm, thêm, sửa, đổi mật khẩu, khóa, xóa | — | — |

<details>
<summary>Chi tiết các endpoint chính</summary>

- **Xác thực (`/api/auth`)**
  - `POST /api/auth/login`: Đăng nhập lấy JWT token và vai trò.
- **Nhóm hàng (`/api/categories`)**
  - `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?keyword=...`
  - `POST /api/categories`, `PUT /api/categories/{id}`, `DELETE /api/categories/{id}`
  - `GET /api/categories/admin-dashboard` (`Admin`), `GET /api/categories/staff-pos` (`Admin, Cashier`)
- **Khách hàng (`/api/customers`)**
  - `GET /api/customers`, `GET /api/customers/{id}`, `GET /api/customers/search?keyword=...`
  - `POST /api/customers`, `PUT /api/customers/{id}`, `DELETE /api/customers/{id}`
- **Sản phẩm (`/api/products`)**
  - `GET /api/products?keyword=...&categoryId=...`, `GET /api/products/{id}`
  - `POST /api/products`, `PUT /api/products/{id}`, `DELETE /api/products/{id}`
  - `POST /api/products/{id}/stock`: Điều chỉnh tồn kho (`{ "delta": 5 }` để tăng, số âm để giảm; tối đa ±1.000.000/lần).
- **Hóa đơn & Chi tiết (`/api/orders`, `/api/order-details`)**
  - `GET /api/orders?keyword=...`, `GET /api/orders/{id}`
  - `POST /api/orders`: Lập hóa đơn bán hàng.
  - `POST /api/orders/{id}/cancel`: Hủy hóa đơn (`Admin`).
  - `GET /api/order-details?orderId=...`, `GET /api/order-details/{id}`
- **Nhân viên (`/api/users`)**
  - `GET /api/users?keyword=...`, `GET /api/users/{id}`
  - `POST /api/users`, `PUT /api/users/{id}`, `DELETE /api/users/{id}`

</details>

---

## Quy tắc nghiệp vụ chính

- **Lập hóa đơn (`POST /api/orders`):**
  - Nhận `customerId`, danh sách `lines` (gồm `productId`, `quantity` từ `1` đến `10.000`, tối đa `100` dòng) và `requestId` (`Guid`) để chống tạo trùng hóa đơn khi client gửi lại cùng giao dịch.
  - Toàn bộ thao tác định giá theo giá bán hiện hành, trừ tồn kho và cộng **1 điểm tích lũy cho mỗi 10.000 đồng** diễn ra trong một transaction (`IsolationLevel.ReadCommitted`).
- **Hủy hóa đơn (`POST /api/orders/{id}/cancel`):**
  - Chỉ `Admin` được phép thực hiện; hoàn trả số lượng tồn kho, thu hồi điểm tích lũy đã cộng của khách hàng và xóa hóa đơn cùng chi tiết trong một transaction.
- **Toàn vẹn dữ liệu & Bảo vệ tài khoản:**
  - Xóa bản ghi đang được tham chiếu (nhóm hàng còn sản phẩm, sản phẩm đã bán, khách hàng/nhân viên đã có hóa đơn) hoặc trùng khóa duy nhất trả về `409 Conflict`.
  - Nhân viên từng lập hóa đơn có thể chuyển sang trạng thái khóa (`IsActive = false`) thay vì xóa.
  - Tài khoản quản trị gốc (`UserId = 1`) và tài khoản đang đăng nhập được bảo vệ, không thể xóa, khóa hoặc đổi sang vai trò khác `Admin`.

---

## Tác giả

- **Họ tên sinh viên:** Nguyễn Thành Nhân
- **Mã sinh viên:** `2124110299`
- **Lớp học phần:** `CCQ2411G`

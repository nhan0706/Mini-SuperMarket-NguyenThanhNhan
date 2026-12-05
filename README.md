# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 1 & Buổi 2 – RESTful Web API, Bảo mật JWT Authentication, Phân quyền Role-Based, Data Annotations & WinForms Client

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API chịu trách nhiệm quản lý dữ liệu In-Memory, kiểm tra hợp lệ dữ liệu bằng **Data Annotations**, xác thực người dùng bằng **JWT Bearer Token** (`AuthController`), phân quyền theo vai trò (`Admin`, `Cashier`) và cung cấp các RESTful API chuẩn hóa (`GET`, `POST`, `PUT`, `DELETE`, `Search`).
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms đóng vai trò giao diện đăng nhập và quản lý tại quầy, sử dụng `HttpClient`, `System.Net.Http.Json` cùng `SessionManager` để lưu trữ JWT Token, đính kèm header `Authorization: Bearer <token>` khi gọi API và phân quyền giao diện theo vai trò đang đăng nhập.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 9.0)
- **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ, Data Annotations
- **Bảo mật & Phân quyền:** `System.IdentityModel.Tokens.Jwt`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `[Authorize]`, `[Authorize(Roles = ...)]`
- **Frontend:** Windows Forms App, `System.Net.Http.Json`, `SessionManager` / `ApiClientService`
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) tích hợp nút **Authorize 🔒** nhập Bearer Token
- **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-NguyenThanhNhan/
│
├── MiniSupermarket.API/                 # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                  # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                  # Thực thể Khách hàng thân thiết (kèm Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs            # API Đăng nhập & cấp phát JWT Token (HS256)
│   │   ├── CategoriesController.cs      # API CRUD, Tìm kiếm Nhóm hàng ([Authorize]) & endpoint phân quyền
│   │   └── CustomersController.cs       # API CRUD, Tìm kiếm, kiểm tra trùng SĐT & phân quyền Xóa (Admin)
│   ├── Properties/
│   │   └── launchSettings.json          # Cấu hình cổng https://localhost:7123 & tự mở Swagger UI
│   └── Program.cs                       # Cấu hình JWT Bearer, Middleware & Swagger Authorize
│
├── MiniSupermarket.WinForms/            # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                # Lưu phiên đăng nhập (JwtToken, CurrentRole) & ApiClientService
│   ├── FormLogin.cs                     # Giao diện Đăng nhập lấy JWT Token từ API
│   ├── Form1.cs                         # Màn hình chính chọn phân hệ nghiệp vụ theo quyền hiện tại
│   ├── FormCategoryManagement.cs        # Giao diện Quản lý Nhóm hàng (gọi API kèm Bearer Token)
│   ├── FormCustomerManagement.cs        # Giao diện Quản lý Khách hàng (kèm Bearer Token & khóa nút Xóa với Cashier)
│   └── Program.cs                       # Điểm khởi chạy ứng dụng (mở FormLogin đầu tiên)
│
├── Mini-SuperMarket-NguyenThanhNhan.sln # Tệp Solution
└── README.md                            # Tài liệu mô tả dự án
```

---

## 🔐 4. Bảo mật JWT & Danh sách API Endpoints

### Tài khoản kiểm thử mặc định
| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền CRUD, truy cập `admin-dashboard`, `staff-pos` và **Xóa khách hàng** |
| `cashier` | `123456` | `Cashier` | Xem / Tìm kiếm / Thêm / Sửa danh mục & khách hàng, truy cập `staff-pos`, **bị khóa quyền Xóa khách hàng** (`403 Forbidden`) |

### 1. Xác thực (`/api/auth`)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Đăng nhập, trả về chuỗi JWT Token (hiệu lực 2 giờ) & `role` |

### 2. Quản lý Nhóm hàng (`/api/categories`)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | `[Authorize]` | Lấy toàn bộ danh sách nhóm hàng |
| `GET` | `/api/categories/{id}` | `[Authorize]` | Lấy chi tiết nhóm hàng theo ID |
| `GET` | `/api/categories/search?keyword=...` | `[Authorize]` | Tìm kiếm nhóm hàng theo tên |
| `POST` | `/api/categories` | `[Authorize]` | Thêm mới nhóm hàng |
| `PUT` | `/api/categories/{id}` | `[Authorize]` | Cập nhật thông tin nhóm hàng |
| `DELETE` | `/api/categories/{id}` | `[Authorize]` | Xóa nhóm hàng theo ID |
| `GET` | `/api/categories/admin-dashboard` | `Admin` | Kiểm tra phân quyền dành riêng cho Quản trị viên |
| `GET` | `/api/categories/staff-pos` | `Admin, Cashier` | Kiểm tra phân quyền chung cho nhân viên POS |

### 3. Quản lý Khách hàng (`/api/customers`)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | `Admin, Cashier` | Lấy toàn bộ danh sách khách hàng |
| `GET` | `/api/customers/{id}` | `Admin, Cashier` | Lấy chi tiết khách hàng theo ID |
| `GET` | `/api/customers/search?keyword=...` | `Admin, Cashier` | Tìm kiếm theo tên hoặc số điện thoại |
| `POST` | `/api/customers` | `Admin, Cashier` | Thêm mới khách hàng (validate Data Annotations & `409 Conflict` nếu trùng SĐT) |
| `PUT` | `/api/customers/{id}` | `Admin, Cashier` | Cập nhật thông tin khách hàng |
| `DELETE` | `/api/customers/{id}` | **`Admin`** | Xóa khách hàng theo ID (chặn `Cashier` với `403 Forbidden`) |

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

### Chạy đồng thời cả 2 Project trên Visual Studio
1. Mở tệp `Mini-SuperMarket-NguyenThanhNhan.sln` bằng Visual Studio.
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Configure Startup Projects...** (hoặc **Properties**).
3. Chọn **Multiple startup projects** và đặt cột **Action** cho cả 2 project thành **Start**:
   - `MiniSupermarket.API` → **Start**
   - `MiniSupermarket.WinForms` → **Start**
4. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI tại `https://localhost:7123/swagger`) và giao diện WinForms (`FormLogin`).

### Kiểm thử nhanh
- **Trên Swagger UI:** Gọi `POST /api/auth/login` để lấy `token` → bấm nút **Authorize 🔒** ở góc phải → dán `token` vào ô Value → thử gọi các API của `Categories` và `Customers`.
- **Trên WinForms:**
  - Đăng nhập `cashier` / `123456` → vào **Quản lý Khách hàng** kiểm tra tải danh sách, Thêm/Sửa/Tìm kiếm thành công và nút **Xóa** bị khóa (`Xóa (Chỉ Admin)`).
  - Đăng nhập `admin` / `123456` → vào **Quản lý Khách hàng** kiểm tra đầy đủ cả 4 thao tác Thêm/Sửa/Xóa/Tìm kiếm.

---

## 👨‍💻 6. Tác giả

- **Họ tên sinh viên:** Nguyễn Thành Nhân
- **Mã sinh viên:** 2124110299
- **Lớp học phần:** CCQ2411G

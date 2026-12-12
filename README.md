# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
> **Bài thực hành:** Buổi 2 – Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0) quản lý dữ liệu, xử lý nghiệp vụ, **cấp phát và xác thực JWT Token**, phân quyền theo vai trò.
* **`MiniSupermarket.WinForms` (Frontend Client):** Windows Forms (.NET 8.0) gọi Web API bằng `HttpClient`, có **màn hình đăng nhập**, lưu phiên làm việc và đính kèm Bearer Token vào mỗi request.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, In-Memory Data, LINQ, Data Annotations
* **Bảo mật:** JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`), thuật toán HS256
* **Frontend:** Windows Forms, `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) có nút **Authorize**

---

## 🔐 3. Chức năng bảo mật Buổi 2 (JWT & Phân quyền)

| Thành phần | Mô tả |
|---|---|
| `AuthController` | `POST /api/auth/login` – kiểm tra tài khoản, sinh JWT (chứa Claims: Name, Role; hạn 2 giờ) |
| `Program.cs` (API) | Cấu hình `AddAuthentication` + `AddJwtBearer`; thứ tự `UseAuthentication()` → `UseAuthorization()`; Swagger hỗ trợ Bearer |
| `CategoriesController` | `[Authorize]` toàn Controller; thêm `GET /admin-dashboard` (chỉ **Admin**) và `GET /staff-pos` (**Admin, Cashier**) |
| `Customer.cs` | Data Annotations: `[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]` → tự động trả **400 BadRequest** |
| `CustomersController` | `[Authorize(Roles = "Admin,Cashier")]`; riêng `Delete` chỉ **Admin** |
| `SessionManager` | Lớp tĩnh lưu `JwtToken`, `CurrentRole`; kèm `ApiClientService` (đăng nhập, gọi API có Bearer Token) |
| `FormLogin` | Màn hình đăng nhập, là form khởi chạy đầu tiên |
| `FormCategoryManagement` / `FormCustomerManagement` | Dùng `GetAuthenticatedClient()` đính kèm Bearer Token cho mọi thao tác CRUD/Search |
| Phân quyền giao diện | Đăng nhập **Cashier** → nút **Xóa** khách hàng bị khóa ("Xóa (Chỉ Admin)") |

### Tài khoản kiểm thử
| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

### Kịch bản kiểm chứng trên Swagger UI
| # | Thao tác | Kết quả |
|---|---|---|
| 1 | `GET /api/categories` khi chưa có Token | **401 Unauthorized** |
| 2 | Đăng nhập `cashier`, Authorize, `GET /api/categories/staff-pos` | **200 OK** |
| 3 | Token `cashier`, `GET /api/categories/admin-dashboard` | **403 Forbidden** |
| 4 | Đăng nhập `admin`, `GET /api/categories/admin-dashboard` | **200 OK** |
| 5 | `GET /api/customers` khi chưa có Token | **401 Unauthorized** |
| 6 | Token `cashier`, `POST /api/customers` với SĐT `12345` hoặc `RewardPoints = -10` | **400 BadRequest** kèm thông báo lỗi |
| 7 | Token `cashier`, `DELETE /api/customers/1` | **403 Forbidden** |
| 8 | Token `admin`, `DELETE /api/customers/1` | **204 NoContent** |

---

## 📂 4. Cấu trúc Solution
```text
Mini-SuperMarket-nguyenminhhung/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng (có Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập, cấp phát JWT Token
│   │   ├── CategoriesController.cs     # CRUD Nhóm hàng + endpoint kiểm tra phân quyền
│   │   └── CustomersController.cs      # CRUD Khách hàng (Delete chỉ Admin)
│   ├── appsettings.json                # Cấu hình JwtSettings:Secret
│   └── Program.cs                      # Cấu hình JWT Bearer, Swagger
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── SessionManager.cs               # Lưu Token/Role + ApiClientService
│   ├── FormLogin.cs                    # Giao diện Đăng nhập
│   ├── FormMain.cs                     # Menu chính
│   ├── FormCategoryManagement.cs       # Quản lý Nhóm hàng (gọi API kèm Token)
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng (kèm Token + phân quyền giao diện)
│   └── Program.cs                      # Khởi chạy FormLogin đầu tiên
│
└── README.md
```

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án
1. Mở tệp `.sln` bằng Visual Studio, chuột phải Solution → **Properties** → **Multiple startup projects**.
2. Đặt Action = **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`, nhấn **F5**.
3. Đăng nhập bằng `admin / 123456` hoặc `cashier / 123456` tại `FormLogin`.

Trước khi chạy API, đặt biến môi trường `JwtSettings__Secret` thành một khóa bí mật ngẫu nhiên đủ dài. Không lưu khóa này trong Git.

> **Lưu ý:** Cổng (Port) trong `BaseAddress` (`https://localhost:7123/api/`) tại `FormLogin.cs`, `SessionManager.cs`, `FormCategoryManagement.cs`, `FormCustomerManagement.cs` phải trùng với cổng HTTPS của `MiniSupermarket.API`.
> Nếu cài NuGet bị lỗi cache: `dotnet nuget locals all --clear`.

---

## 👨‍💻 6. Tác giả
* **Họ tên sinh viên:** nguyenminhhung
* **Mã sinh viên:** 2124110187
* **Lớp học phần:** CCQ2411F

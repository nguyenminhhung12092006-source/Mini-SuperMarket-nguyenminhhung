# Mini-SuperMarket-nguyenminhhung

Bài thực hành Buổi 1 + Buổi 2 + Buổi 3 - Lập trình Ứng dụng .NET Core: **Hệ thống quản lý siêu thị mini** (Backend Web API + WinForms Client).

- **Buổi 1:** CRUD Nhóm hàng (Categories) và Khách hàng (Customers).
- **Buổi 2:** Bảo mật & phân quyền **JWT** cho Web API, Data Annotations cho Customer, màn hình đăng nhập `FormLogin` + `SessionManager` trên WinForms.
- **Buổi 3:** Tích hợp **SQL Server** + **Entity Framework Core Code-First** (Migrations, LINQ async/await), thay dữ liệu In-Memory bằng CSDL thật cho Categories và Customers.
- **Phụ lục Buổi 3:** Khởi tạo đủ **6 thực thể (Models)** `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails` và **Data Seeding** toàn diện (mỗi bảng tối thiểu 15 dòng).

- Sinh viên: Nguyễn Minh Hùng
- MSSV: 2124110187
- Lớp: CCQ2411F

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8), Swagger UI, xác thực JWT Bearer, lưu dữ liệu vào SQL Server bằng EF Core Code-First (thư mục `Models`, `Data`, `Controllers`, `Migrations`) |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8), dùng `HttpClient` + `System.Net.Http.Json` gọi API |

## Chức năng

- **Nhóm hàng (Categories)**: Xem danh sách, xem chi tiết, tìm kiếm theo tên, thêm, sửa, xóa.
- **Khách hàng (Customers)**: Xem danh sách, xem chi tiết, tìm kiếm theo tên hoặc số điện thoại, thêm (báo lỗi 409 nếu trùng số điện thoại), sửa, xóa.

### Chức năng Buổi 2 (Bảo mật JWT)

- **`AuthController`**: `POST /api/auth/login` kiểm tra tài khoản và cấp phát JWT Token (HS256, sống 2 giờ, chứa Claims `Name` và `Role`).
- **Cấu hình JWT** trong `Program.cs` (`AddAuthentication` + `AddJwtBearer`, `UseAuthentication()` đặt trước `UseAuthorization()`), khóa bí mật đọc từ `appsettings.json` (`JwtSettings:Secret`). Swagger UI có nút **Authorize** để dán token.
- **Phân quyền**:
  - `CategoriesController`: `[Authorize]` (đăng nhập là gọi được); `GET /api/categories/admin-dashboard` chỉ **Admin**; `GET /api/categories/staff-pos` cho **Admin, Cashier**.
  - `CustomersController`: `[Authorize(Roles = "Admin,Cashier")]`; riêng `DELETE` chỉ **Admin**.
- **Data Annotations** trên `Customer.cs` (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`): dữ liệu sai trả về **400 BadRequest** kèm thông báo lỗi chi tiết.
- **WinForms**: `FormLogin` (màn hình khởi chạy đầu tiên), `SessionManager` lưu Token và Role, `GetAuthenticatedClient()` đính kèm `Bearer Token` vào mọi request; `FormCustomerManagement` khóa nút **Xóa** khi đăng nhập bằng Cashier.
- **Đăng xuất**: nút **Đăng xuất** trên `FormMain` hỏi xác nhận, đóng các form quản lý đang mở, xóa Token/Role bằng `SessionManager.Clear()` rồi quay về `FormLogin` để đăng nhập lại (tắt `FormMain` bằng nút X vẫn thoát ứng dụng).

### Chức năng Buổi 3 (SQL Server + EF Core Code-First)

- **Gói NuGet** (MiniSupermarket.API): `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design` (bản 8.0.11).
- **Models** có Data Annotations ánh xạ bảng: `Category` (`Categories`), `Product` (`Products`, khóa ngoại `CategoryId` -> quan hệ 1 - N với `Category`), `Customer` (`Customers`); phần Phụ lục bổ sung thêm `User`, `Order`, `OrderDetail` (xem mục *Phụ lục* bên dưới).
- **`Data/SupermarketDbContext.cs`**: khai báo đủ 6 `DbSet` (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`); **Data Seeding** bằng `HasData()`; các Unique Index; `Customer` có giá trị mặc định `RewardPoints = 0`, `MembershipRank = 'Chuẩn'`.
- **Chuỗi kết nối** `ConnectionStrings:DefaultConnection` trong `appsettings.json` (CSDL `NguyenMinhHung_MiniSupermarketDb`), đăng ký bằng `AddDbContext<SupermarketDbContext>(UseSqlServer)` trong `Program.cs`.
- **`CategoriesController`, `CustomersController`** truy vấn SQL Server bằng EF Core (`ToListAsync`, `FindAsync`, `AnyAsync`, `SaveChangesAsync`, `AsNoTracking`) theo async/await; vẫn giữ nguyên phân quyền JWT của Buổi 2. Cập nhật khách hàng trùng số điện thoại với người khác trả về **409 Conflict**.
- **WinForms** không cần sửa: dữ liệu thao tác trên `FormCategoryManagement` / `FormCustomerManagement` được lưu vĩnh viễn trong SQL Server, tắt và mở lại ứng dụng vẫn còn.

#### Tạo CSDL bằng Migrations

Thư mục `MiniSupermarket.API/Migrations/` đã có sẵn 3 migration (đã đưa lên GitHub cùng solution):

| Migration | Nội dung |
|---|---|
| `InitialCreateDatabase` | Tạo bảng `Categories`, `Products` (khóa ngoại `CategoryId`) và nạp sẵn 5 nhóm hàng |
| `AddCustomersTable` | Tạo bảng `Customers` (Unique Index `PhoneNumber`) và nạp sẵn 3 khách hàng mẫu |
| `InitFullDatabaseWithSeedData` | (Phụ lục) Bổ sung bảng `Users`, `Orders`, `OrderDetails`, các Unique Index và nạp đủ dữ liệu mồi cho 6 bảng |

Cách dựng CSDL trên máy mới: mở **Tools -> NuGet Package Manager -> Package Manager Console**, chọn *Default project* = `MiniSupermarket.API`, rồi chạy:

```
Update-Database
```

EF Core tự tạo CSDL `NguyenMinhHung_MiniSupermarketDb` cùng 6 bảng và dữ liệu mẫu (xem câu lệnh kiểm tra ở mục *Phụ lục*).

Các lệnh đã dùng để sinh migration (chỉ cần chạy lại khi sửa Model):

```
Add-Migration InitialCreateDatabase
Update-Database
Add-Migration AddCustomersTable
Update-Database
Add-Migration InitFullDatabaseWithSeedData
Update-Database
```

> Chuỗi kết nối mặc định dùng Windows Authentication (`Server=localhost`). Nếu dùng máy phòng máy với tài khoản `sa` (sau khi đặt lại mật khẩu bằng `ALTER LOGIN sa WITH PASSWORD = '123456';` trong SSMS), đổi thành:
> `Server=.;Database=NguyenMinhHung_MiniSupermarketDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` (SQL Express: `Server=.\SQLEXPRESS`).

### Phụ lục: 6 thực thể (Models) & Data Seeding toàn diện

Mô hình CSDL chuẩn 3NF gồm 6 bảng, mỗi bảng là một lớp trong `MiniSupermarket.API/Models/` và được khai báo trong `SupermarketDbContext`:

| Bảng | Model | Quan hệ / ràng buộc | Số dòng mẫu |
|---|---|---|---|
| `Users` | `User.cs` | Unique `Username`; vai trò Admin, Cashier, Warehouse | 15 |
| `Categories` | `Category.cs` | 1 - N với `Products`; Unique `CategoryName` | 15 |
| `Products` | `Product.cs` | FK `CategoryId` -> `Categories`; Unique `Barcode` | 20 |
| `Customers` | `Customer.cs` | 1 - N với `Orders`; Unique `PhoneNumber` | 15 |
| `Orders` | `Order.cs` | FK `CustomerId` -> `Customers`; Unique `OrderCode` | 15 |
| `OrderDetails` | `OrderDetail.cs` | FK `OrderId` -> `Orders`, FK `ProductId` -> `Products` | 18 |

Dữ liệu mồi nạp bằng `modelBuilder.Entity<T>().HasData(...)` trong `OnModelCreating`. Sau khi chạy `Update-Database`, kiểm tra trong SSMS:

```sql
SELECT COUNT(*) FROM dbo.Users;         -- 15
SELECT COUNT(*) FROM dbo.Categories;    -- 15
SELECT COUNT(*) FROM dbo.Products;      -- 20
SELECT COUNT(*) FROM dbo.Customers;     -- 15
SELECT COUNT(*) FROM dbo.Orders;        -- 15
SELECT COUNT(*) FROM dbo.OrderDetails;  -- 18
SELECT * FROM dbo.__EFMigrationsHistory; -- 3 migration
```

> Lưu ý: bảng `Users` hiện chỉ là dữ liệu mẫu cho mô hình 6 bảng. Việc đăng nhập (JWT) vẫn dùng tài khoản cố định trong `AuthController` (xem mục *Tài khoản mẫu*). Dữ liệu `Customers` của Phụ lục (15 khách hàng) thay thế 3 khách hàng mẫu ban đầu của bài tập Buổi 3.

### Tài khoản mẫu

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

## Danh sách API

| Method | Endpoint | Chức năng |
|---|---|---|
| POST | `/api/auth/login` | Đăng nhập, nhận JWT Token (công khai) |
| GET | `/api/categories/admin-dashboard` | Kiểm tra quyền Admin (chỉ Admin) |
| GET | `/api/categories/staff-pos` | Kiểm tra quyền nhân viên (Admin, Cashier) |
| GET | `/api/categories` | Lấy danh sách nhóm hàng |
| GET | `/api/categories/{id}` | Lấy chi tiết nhóm hàng |
| GET | `/api/categories/search?keyword=` | Tìm kiếm nhóm hàng |
| POST | `/api/categories` | Thêm nhóm hàng |
| PUT | `/api/categories/{id}` | Cập nhật nhóm hàng |
| DELETE | `/api/categories/{id}` | Xóa nhóm hàng |
| GET | `/api/customers` | Lấy danh sách khách hàng |
| GET | `/api/customers/{id}` | Lấy chi tiết khách hàng |
| GET | `/api/customers/search?keyword=` | Tìm theo tên hoặc số điện thoại |
| POST | `/api/customers` | Thêm khách hàng |
| PUT | `/api/customers/{id}` | Cập nhật khách hàng |
| DELETE | `/api/customers/{id}` | Xóa khách hàng (**chỉ Admin**) |

## Hướng dẫn chạy

1. Mở `Mini-SuperMarket-nguyenminhhung.sln` bằng Visual Studio 2022 (cần workload *ASP.NET and web development* và *.NET desktop development*).
2. Lần đầu chạy HTTPS, tin cậy chứng chỉ phát triển: `dotnet dev-certs https --trust`.
3. Kiểm thử Backend: chuột phải `MiniSupermarket.API` -> **Set as Startup Project** -> **F5** -> thử các endpoint trên Swagger UI.
4. Chạy cả 2 project: chuột phải Solution -> **Configure Startup Projects** -> **Multiple startup projects** -> đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` là **Start** -> **F5**.
5. Trước lần chạy đầu tiên: mở Package Manager Console (Default project = `MiniSupermarket.API`) và chạy `Update-Database` để tạo CSDL từ các migration có sẵn.
6. Đăng nhập bằng `admin / 123456` hoặc `cashier / 123456`, rồi trên form chính chọn **Quản lý Nhóm hàng** hoặc **Quản lý Khách hàng**.

### Kịch bản kiểm thử trên Swagger UI

1. `GET /api/categories` khi chưa có Token -> **401 Unauthorized**.
2. `POST /api/auth/login` với `cashier / 123456` -> copy `token` -> bấm **Authorize** -> dán `Bearer <token>`.
3. `GET /api/categories/staff-pos` -> **200 OK**; `GET /api/categories/admin-dashboard` -> **403 Forbidden**.
4. Đăng nhập lại bằng `admin / 123456` -> `GET /api/categories/admin-dashboard` -> **200 OK**.
5. Với Token cashier: `POST /api/customers` có `phoneNumber = "12345"` hoặc `rewardPoints = -10` -> **400 BadRequest**; `DELETE /api/customers/1` -> **403**. Với Token admin -> **204 NoContent**.

> API chạy tại `https://localhost:7123` (cấu hình trong `Properties/launchSettings.json`). Nếu đổi port, sửa `BaseAddress` trong `SessionManager.cs`, `FormLogin.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` cho khớp.
## 👨‍💻 6. Tác giả
* **Họ tên sinh viên:** nguyenminhhung
* **Mã sinh viên:** 2124110187
* **Lớp học phần:** CCQ2411F

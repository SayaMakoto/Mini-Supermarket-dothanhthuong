# Hệ thống quản lý siêu thị mini

Ứng dụng quản lý siêu thị mini theo mô hình Client–Server, gồm ASP.NET Core Web API và WinForms. Backend dùng SQL Server với EF Core Code-First để lưu danh mục, sản phẩm, khách hàng, tài khoản, hóa đơn và chi tiết hóa đơn; JWT phân quyền Admin, Cashier và Warehouse.

## Công nghệ

- C#, .NET 10
- ASP.NET Core Web API, Entity Framework Core, LINQ, SQL Server
- EF Core Code-First, Migrations và Data Seeding
- Windows Forms, `HttpClient`, `System.Net.Http.Json`
- JWT Bearer Authentication
- Swagger UI (`Swashbuckle.AspNetCore`)

## Cấu trúc solution

```text
MiniSupermarket.API/
├── Controllers/
│   ├── AuthController.cs                 # Đăng nhập, cấp JWT theo vai trò
│   ├── CategoriesController.cs           # API CRUD danh mục và kiểm tra role
│   ├── ProductsController.cs             # API CRUD sản phẩm, chỉ Admin được xóa
│   ├── CustomersController.cs            # API EF Core cho khách hàng, chỉ Admin được xóa
│   ├── UsersController.cs                 # Quản lý tài khoản, chỉ Admin
│   ├── OrdersController.cs                # Quản lý hóa đơn và checkout POS
│   └── OrderDetailsController.cs           # Quản lý chi tiết hóa đơn
├── Models/
│   ├── Category.cs
│   ├── Product.cs
│   └── Customer.cs                       # Model khách hàng và Data Annotations
├── Data/
│   └── SupermarketDbContext.cs            # DbSet và dữ liệu seed
├── Migrations/                            # Lịch sử thay đổi schema EF Core
└── Program.cs                            # SQL Server DI, JWT, middleware, Swagger

MiniSupermarket.WinForms/
├── FormLogin.cs                          # Màn hình đăng nhập
├── FormDashboard.cs                      # Main shell: sidebar, header và vùng nội dung form con
├── FormDashboard.Designer.cs             # Bố cục shell, menu và contentPanel
├── FormPOS.cs                            # Quét mã, giỏ hàng, tìm khách và thanh toán
├── FormQuickReport.cs                    # Báo cáo nhanh dành cho Admin
├── FormCategoryManagement.cs             # CRUD và tìm kiếm danh mục
├── FormProductManagement.cs              # CRUD và tìm kiếm sản phẩm
├── FormCustomerManagement.cs             # CRUD và tìm kiếm khách hàng
├── FormUserManagement.cs                 # Quản lý tài khoản (Admin)
├── FormOrderManagement.cs                # Quản lý hóa đơn (Admin)
├── FormOrderDetailManagement.cs          # Quản lý chi tiết hóa đơn (Admin)
├── SessionManager.cs                     # Lưu JWT, role và kết thúc phiên
└── Program.cs                            # Khởi chạy FormLogin khi mở ứng dụng
```

## Kiến trúc WinForms: FormMainShell

`FormDashboard` đảm nhiệm vai trò **Main Shell** sau khi đăng nhập (có thể hiểu là `FormMainShell`). Form gồm sidebar điều hướng, thanh tiêu đề và `contentPanel` làm vùng hiển thị nội dung. Shell đọc vai trò từ `SessionManager`, lọc các nút menu, rồi nạp form được chọn vào `contentPanel`.

Điều hướng dùng `ShowChildForm(Form childForm, string title, Button activeButton)`: shell gỡ, đóng và giải phóng form cũ; form mới được đặt `TopLevel = false`, bỏ viền, `Dock = Fill` rồi thêm vào panel. Shell cập nhật tiêu đề trang và trạng thái nút menu. Khi đăng xuất, phiên được xóa và người dùng trở lại màn hình đăng nhập.

### Danh sách Form con được mở động

| Form con | Mục menu | Vai trò |
| --- | --- | --- |
| `FormPOS` | Bán hàng POS | Admin, Cashier |
| `FormCategoryManagement` | Quản lý Danh mục | Admin, Warehouse |
| `FormProductManagement` | Quản lý Sản phẩm | Admin, Warehouse |
| `FormCustomerManagement` | Quản lý Khách hàng | Admin, Cashier |
| `FormQuickReport` | Báo cáo nhanh | Admin |
| `FormUserManagement` | Quản lý Tài khoản | Admin |
| `FormOrderManagement` | Quản lý Hóa đơn | Admin |
| `FormOrderDetailManagement` | Chi tiết hóa đơn | Admin |

Màn hình mặc định sau đăng nhập: Admin mở danh mục, Cashier mở POS, Warehouse mở quản lý sản phẩm.

### Ma trận phân quyền menu

| Chức năng | Admin | Cashier | Warehouse |
| --- |:---:|:---:|:---:|
| Bán hàng POS | ✓ | ✓ | — |
| Quản lý danh mục | ✓ | — | ✓ |
| Quản lý sản phẩm | ✓ | — | ✓ |
| Quản lý khách hàng | ✓ | ✓ | — |
| Báo cáo doanh thu | ✓ | — | — |
| Quản lý tài khoản | ✓ | — | — |
| Quản lý hóa đơn | ✓ | — | — |
| Chi tiết hóa đơn | ✓ | — | — |

Ma trận trên mô tả menu WinForms. Backend vẫn kiểm tra quyền API; một số thao tác như xóa hoặc cập nhật có giới hạn riêng theo vai trò như mô tả ở mục [Bảo mật và phân quyền JWT](#bảo-mật-và-phân-quyền-jwt).

## Bảo mật và phân quyền JWT

`AuthController` cung cấp endpoint `POST /api/auth/login`. Tài khoản mẫu phục vụ bài thực hành:

| Tài khoản | Mật khẩu | Vai trò |
| --- | --- | --- |
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |
| `warehouse` | `123456` | Warehouse |

Đăng nhập thành công trả về JWT và vai trò. Các tài khoản đăng nhập mẫu hiện được khai báo trong `AuthController`. `Program.cs` cấu hình JwtBearer để xác thực chữ ký token, sau đó gọi `UseAuthentication()` trước `UseAuthorization()`. Swagger có nút **Authorize** để nhập token và gửi Bearer header.

- `Admin` có toàn quyền; `Cashier` có POS và khách hàng; `Warehouse` thao tác danh mục và sản phẩm. Backend kiểm tra vai trò theo từng thao tác.
- Warehouse được thêm/cập nhật danh mục và sản phẩm; thao tác xóa chỉ Admin. Cashier không được sửa hoặc xóa sản phẩm.
- Các endpoint khách hàng cho phép Admin và Cashier; riêng `DELETE /api/customers/{id}` chỉ cho phép Admin.
- `POST /api/orders/checkout` tạo hóa đơn, chi tiết hóa đơn và trừ tồn kho trong một transaction.
- API người dùng chỉ cho phép Admin; form hỗ trợ thêm, cập nhật, đặt lại mật khẩu và khóa/mở khóa tài khoản.
- Cashier bị khóa nút Xóa khách hàng trên giao diện; quyền xóa cũng được kiểm tra ở Backend.
- Cashier cũng bị khóa nút Xóa sản phẩm trên giao diện; Backend tiếp tục kiểm tra role Admin cho endpoint xóa.
- `SessionManager` giữ JWT và vai trò trong phiên hiện tại. Các form quản lý đính kèm `Authorization: Bearer <token>` khi gọi API. Đăng xuất xóa thông tin phiên và token lưu trong client.

## SQL Server và EF Core Code-First

### Chuỗi kết nối

Chuỗi kết nối mặc định được khai báo trong `MiniSupermarket.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DoThanhThuongMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

`Program.cs` đọc chuỗi `DefaultConnection` và đăng ký `SupermarketDbContext` với SQL Server qua Dependency Injection. Nếu SQL Server của bạn dùng instance khác, hãy cập nhật `Server` cho phù hợp. `TrustServerCertificate=True` dùng cho môi trường phát triển cục bộ.

### Code-First và migrations

Entity Framework Core tạo schema SQL Server dựa trên các model và cấu hình trong `SupermarketDbContext`. Các migration hiện có tạo bảng `Categories`, `Products`, `Customers`, `Users`, `Orders`, `OrderDetails` và nạp ít nhất 15 dòng dữ liệu mẫu cho mỗi bảng chính.

Để tạo hoặc cập nhật database trong Visual Studio:

1. Chọn `MiniSupermarket.API` làm **Startup Project**.
2. Mở **Tools → NuGet Package Manager → Package Manager Console**.
3. Chọn `MiniSupermarket.API` ở ô **Default project**.
4. Với database mới hoặc đang thiếu migration, chạy:

   ```powershell
   Update-Database
   ```

5. Khi thay đổi model/schema trong tương lai, tạo migration rồi áp dụng:

   ```powershell
   Add-Migration <TenMigration>
   Update-Database
   ```

Không cần chạy lại `Add-Migration AddCustomersTable` nếu migration này đã tồn tại trong thư mục `Migrations`. Sau khi cập nhật, trong SSMS hãy Refresh thư mục **Tables** của database `DoThanhThuongMiniSupermarketDb`; bảng sẽ có tên `dbo.Customers`.

### Phân hệ Customers

`CustomersController` dùng `SupermarketDbContext` và các thao tác EF Core bất đồng bộ để lưu trực tiếp vào SQL Server, không còn lưu danh sách khách hàng trên RAM. Các endpoint gồm:

| Phương thức | Endpoint | Chức năng |
| --- | --- | --- |
| GET | `/api/customers` | Lấy danh sách khách hàng |
| GET | `/api/customers/{id}` | Lấy khách hàng theo mã |
| GET | `/api/customers/search?keyword=...` | Tìm theo tên hoặc số điện thoại |
| POST | `/api/customers` | Thêm khách hàng; từ chối số điện thoại trùng |
| PUT | `/api/customers/{id}` | Cập nhật thông tin, điểm và hạng thành viên |
| DELETE | `/api/customers/{id}` | Xóa khách hàng, chỉ Admin |

Các API khách hàng cần JWT của Admin hoặc Cashier; quyền xóa được giới hạn ở cả giao diện WinForms và Backend. Có thể kiểm tra các endpoint trên Swagger UI sau khi chạy `Update-Database` và đăng nhập lấy token.

## Chạy ứng dụng

1. Mở solution `Mini-Supermarket-dothanhthuong.slnx` bằng Visual Studio.
2. Chọn **Solution Properties → Startup Project → Multiple startup projects**.
3. Đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**.
4. Nhấn **F5**. API chạy ở `https://localhost:7077`; WinForms mở `FormLogin` đầu tiên.
5. Đăng nhập bằng một trong các tài khoản mẫu ở trên để mở dashboard. Menu được lọc theo vai trò: Admin có POS, danh mục, sản phẩm, khách hàng, báo cáo, tài khoản và hóa đơn; Cashier có POS và khách hàng; Warehouse có danh mục và sản phẩm. Chọn **Đăng xuất** để quay lại màn hình đăng nhập.

Địa chỉ API hiện được dùng trong WinForms là `https://localhost:7077/api/`. Nếu thay cổng HTTPS trong `MiniSupermarket.API/Properties/launchSettings.json`, hãy cập nhật `BaseAddress` trong các form quản lý và `SessionManager.cs` cho khớp.

## Kiểm chứng trên Swagger UI

Mở `https://localhost:7077/swagger` khi API đang chạy ở môi trường Development.

1. Gọi `GET /api/categories` khi chưa đăng nhập: kết quả mong đợi là `401 Unauthorized`.
2. Gọi `POST /api/auth/login` với `cashier` / `123456`, sao chép `token` trong phản hồi.
3. Bấm **Authorize**, dán token vào ô Bearer rồi xác nhận. Swagger tự gửi token dưới dạng Bearer.
4. Gọi `GET /api/categories/staff-pos`: mong đợi `200 OK`; gọi `GET /api/categories/admin-dashboard`: mong đợi `403 Forbidden`.
5. Đăng nhập bằng `admin` / `123456`, cấp token mới trong **Authorize** và gọi `admin-dashboard`: mong đợi `200 OK`.

## Tác giả

- Họ tên: Đỗ Thanh Thưởng
- Mã sinh viên: 2124110206
- Lớp học phần: CCQ2411F

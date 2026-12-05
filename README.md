# Hệ thống quản lý siêu thị mini

Ứng dụng quản lý danh mục và khách hàng theo mô hình Client–Server, gồm Web API và WinForms. Backend dùng JWT để xác thực người dùng và phân quyền theo vai trò Admin/Cashier.

## Công nghệ

- C#, .NET 10
- ASP.NET Core Web API, In-Memory data, LINQ
- Windows Forms, `HttpClient`, `System.Net.Http.Json`
- JWT Bearer Authentication
- Swagger UI (`Swashbuckle.AspNetCore`)

## Cấu trúc solution

```text
MiniSupermarket.API/
├── Controllers/
│   ├── AuthController.cs                 # Đăng nhập, cấp JWT cho Admin/Cashier
│   ├── CategoriesController.cs           # API CRUD danh mục và kiểm tra role
│   └── CustomersController.cs            # API khách hàng, chỉ Admin được xóa
├── Models/
│   ├── Category.cs
│   └── Customer.cs                       # Model khách hàng và Data Annotations
└── Program.cs                            # Cấu hình JWT, middleware, Swagger

MiniSupermarket.WinForms/
├── FormLogin.cs                          # Màn hình đăng nhập
├── FormDashboard.cs                      # Sidebar và vùng hiển thị form quản lý
├── FormCategoryManagement.cs             # CRUD và tìm kiếm danh mục
├── FormCustomerManagement.cs             # CRUD và tìm kiếm khách hàng
├── SessionManager.cs                     # Lưu JWT, role và kết thúc phiên
└── Program.cs                            # Khởi chạy FormLogin khi mở ứng dụng
```

## Bảo mật và phân quyền JWT

`AuthController` cung cấp endpoint `POST /api/auth/login`. Tài khoản mẫu phục vụ bài thực hành:

| Tài khoản | Mật khẩu | Vai trò |
| --- | --- | --- |
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

Đăng nhập thành công trả về JWT và vai trò. `Program.cs` cấu hình JwtBearer để xác thực chữ ký token, sau đó gọi `UseAuthentication()` trước `UseAuthorization()`. Swagger có nút **Authorize** để nhập token và gửi Bearer header.

- Các endpoint danh mục yêu cầu đăng nhập. `staff-pos` cho phép Admin và Cashier; `admin-dashboard` chỉ cho phép Admin.
- Các endpoint khách hàng cho phép Admin và Cashier; riêng `DELETE /api/customers/{id}` chỉ cho phép Admin.
- Cashier bị khóa nút Xóa khách hàng trên giao diện; quyền xóa cũng được kiểm tra ở Backend.
- `SessionManager` giữ JWT và vai trò trong phiên hiện tại. Các form quản lý đính kèm `Authorization: Bearer <token>` khi gọi API. Đăng xuất xóa thông tin phiên và token lưu trong client.

## Chạy ứng dụng

1. Mở solution `Mini-Supermarket-dothanhthuong.slnx` bằng Visual Studio.
2. Chọn **Solution Properties → Startup Project → Multiple startup projects**.
3. Đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**.
4. Nhấn **F5**. API chạy ở `https://localhost:7077`; WinForms mở `FormLogin` đầu tiên.
5. Đăng nhập bằng một trong các tài khoản mẫu ở trên để mở dashboard. Sidebar cho phép chuyển giữa **Quản lý Danh mục** và **Quản lý Khách hàng**. Chọn **Đăng xuất** để quay lại màn hình đăng nhập.

Địa chỉ API hiện được dùng trong WinForms là `https://localhost:7077/api/`. Nếu thay cổng HTTPS trong `MiniSupermarket.API/Properties/launchSettings.json`, hãy cập nhật `BaseAddress` trong `SessionManager.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` cho khớp.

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

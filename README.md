# QUẢN LÝ NHÂN VIÊN

## 1. Tên đề tài
**QUẢN LÝ NHÂN VIÊN** (Ứng dụng WinForms C# theo kiến trúc 3 tầng kết nối SQL Server)

## 2. Thông tin sinh viên
- **Họ và tên:** Hồ Hoàng Ngọc
- **MSSV:** 24800600630
- **Ngôn ngữ:** C#
- **IDE:** Visual Studio 2022+
- **Cơ sở dữ liệu:** SQL Server

## 3. Mô tả chương trình
Chương trình **Quản lý nhân viên** hỗ trợ quản lý danh sách nhân viên gồm các thông tin: Mã số nhân viên (`MSNV`), Tên nhân viên (`TenNV`) và Lương cơ bản (`LuongCB`). Ứng dụng được tổ chức theo mô hình 3 tầng rõ ràng (UI - BLL - DAL), giao tiếp với SQL Server thông qua Entity Framework Core, có kiểm tra dữ liệu đầu vào và hiển thị thông báo rõ ràng khi thao tác thành công hoặc thất bại.

## 4. Công nghệ sử dụng
- **Ngôn ngữ & Framework:** C#, .NET 10 (`net10.0` cho DAL/BLL, `net10.0-windows` cho WinForms UI)
- **Giao diện:** Windows Forms (WinForms)
- **ORM / Truy cập dữ liệu:** Entity Framework Core `10.0.9` (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`)
- **Cơ sở dữ liệu:** SQL Server (`(localdb)\MSSQLLocalDB` hoặc SQL Server Express `.\SQLEXPRESS`)
- **IDE:** Visual Studio 2022 / Visual Studio Community

## 5. Kiến trúc project (3 tầng)
Solution `QuanLyNhanVien.sln` được chia thành 3 project độc lập theo đúng kiến trúc 3 tầng:

1. **DAL (`QuanLyNhanVien.DAL`) – Tầng truy cập dữ liệu:**
   - `Entities/Employee.cs`: Định nghĩa thực thể `Employee` ánh xạ tới bảng `Employees` (`MSNV`, `TenNV`, `LuongCB`).
   - `AppDbContext.cs`: Cấu hình `DbContext`, chuỗi kết nối SQL Server và collation `Latin1_General_100_CI_AS` cho `MSNV`.
   - `EmployeeRepository.cs`: Thực hiện các thao tác CRUD (`EnsureCreated`, `GetAll`, `GetById`, `Search`, `Add`, `Update`, `Delete`) với SQL Server.
   - `Migrations/`: Chứa EF Core Migration khởi tạo bảng `Employees`.
2. **BLL (`QuanLyNhanVien.BLL`) – Tầng xử lý nghiệp vụ:**
   - `EmployeeService.cs`: Kiểm tra hợp lệ dữ liệu đầu vào (không để trống `MSNV`/`TenNV`, giới hạn độ dài, kiểm tra định dạng lương hợp lệ >= 0, kiểm tra trùng mã nhân viên) và gọi `EmployeeRepository`.
3. **UI (`QuanLyNhanVien.UI`) – Tầng giao diện người dùng:**
   - `Form1.cs`: Giao diện chính hiển thị danh sách nhân viên bằng `ListView`, thanh tìm kiếm, nút Làm mới, Thêm, Sửa, Xóa, Thoát và thông tin sinh viên.
   - `Form2.cs`: Hộp thoại nhập/chỉnh sửa thông tin nhân viên (`MSNV`, `TenNV`, `LuongCB`).

## 6. Cấu trúc thư mục
```text
QuanLyNhanVien-HoHoangNgoc/
├── QuanLyNhanVien.sln              # File Solution chính
├── .gitignore                      # Loại trừ bin, obj, .vs, file DB cá nhân...
├── README.md                       # Tài liệu hướng dẫn tiếng Việt
├── database/
│   └── QuanLyNhanVien.sql          # Script SQL tạo database, bảng Employees và dữ liệu mẫu
├── QuanLyNhanVien.DAL/             # Tầng DAL (Entity, DbContext, Repository, Migrations)
├── QuanLyNhanVien.BLL/             # Tầng BLL (EmployeeService, kiểm tra nghiệp vụ)
└── QuanLyNhanVien.UI/              # Tầng UI (Program, Form1, Form2)
```

## 7. Hướng dẫn cài đặt
1. Cài đặt **Visual Studio 2022** (chọn workload *.NET desktop development*).
2. Cài đặt **SQL Server** hoặc **SQL Server Express / LocalDB** (có sẵn khi cài Visual Studio).
3. Mở file `QuanLyNhanVien.sln` bằng Visual Studio.
4. Restore NuGet Packages (Visual Studio tự động restore khi build, hoặc chạy `dotnet restore`).

## 8. Hướng dẫn tạo database
Chương trình tự động gọi `EnsureCreated()` khi khởi động để tạo database nếu chưa có. Tuy nhiên, bạn có thể tạo sẵn database và dữ liệu mẫu bằng file script đi kèm:

- **Cách 1 (SQL Server Management Studio - SSMS):**
  Mở file `database/QuanLyNhanVien.sql` bằng SSMS, kết nối vào `(localdb)\MSSQLLocalDB` (hoặc instance bạn sử dụng) và nhấn **Execute**.
- **Cách 2 (Dòng lệnh `sqlcmd` với UTF-8):**
  ```powershell
  sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -i "database\QuanLyNhanVien.sql"
  ```
- **Lưu ý chuỗi kết nối:** Mặc định trong `QuanLyNhanVien.DAL/AppDbContext.cs` sử dụng `Server=(localdb)\MSSQLLocalDB;Database=QuanLyNhanVien;Trusted_Connection=True;TrustServerCertificate=True;`. Nếu máy bạn dùng SQL Server Express (`.\SQLEXPRESS`), hãy cập nhật lại tên `Server` trong `AppDbContext.cs`.

## 9. Hướng dẫn chạy chương trình
1. Mở `QuanLyNhanVien.sln` trong Visual Studio.
2. Đặt `QuanLyNhanVien.UI` làm **Startup Project** (chuột phải vào `QuanLyNhanVien.UI` -> *Set as Startup Project*).
3. Nhấn **F5** (hoặc nút **Start**) để biên dịch và chạy chương trình.
4. Hoặc chạy bằng dòng lệnh tại thư mục gốc:
   ```powershell
   dotnet run --project QuanLyNhanVien.UI\QuanLyNhanVien.UI.csproj
   ```

## 10. Mô tả các chức năng
- **Hiển thị danh sách nhân viên:** Tự động tải toàn bộ danh sách nhân viên từ SQL Server lên `ListView` khi mở ứng dụng.
- **Thêm nhân viên:** Nhấn nút **Thêm**, nhập `MSNV`, `Tên nhân viên`, `Lương CB` trong `Form2` -> **Đồng ý**. Hệ thống kiểm tra trùng mã và định dạng lương trước khi lưu, sau đó thông báo kết quả.
- **Sửa thông tin nhân viên:** Chọn một nhân viên trong danh sách -> nhấn **Sửa**. `MSNV` được khóa chỉ đọc (`ReadOnly`), cho phép cập nhật `Tên nhân viên` và `Lương CB`, kèm thông báo khi lưu thành công.
- **Xóa nhân viên:** Chọn một nhân viên -> nhấn **Xóa** -> xác nhận hộp thoại `Yes/No` -> xóa khỏi SQL Server và thông báo kết quả.
- **Tìm kiếm nhân viên:** Nhập từ khóa (`MSNV` hoặc `Tên NV`) vào ô tìm kiếm và nhấn **Tìm kiếm** (hoặc phím `Enter`) để lọc danh sách.
- **Làm mới dữ liệu:** Nhấn **Làm mới** để xóa bộ lọc tìm kiếm và tải lại toàn bộ danh sách nhân viên mới nhất từ cơ sở dữ liệu.
- **Kiểm tra dữ liệu nhập:** Không cho phép để trống `MSNV`/`Tên NV`, giới hạn độ dài, kiểm tra `Lương CB` là số >= 0 và không vượt quá giới hạn cho phép.

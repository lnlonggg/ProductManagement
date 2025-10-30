# Bài kiểm tra ASP.NET Core MVC - Quản lý Sản phẩm

Bài tập kiểm tra môn Lập trình .NET Doanh nghiệp, thực hiện xây dựng một ứng dụng web CRUD (Thêm, Sửa, Xóa, Xem) theo kiến trúc 3 tầng (Repository - Service - Controller).

### Thông tin sinh viên
* **Họ và tên:** Lý Ngọc Long
* **Mã sinh viên:** 22103100235
* **Lớp:** DHTI16A4HN 

---

## Yêu cầu & Lưu ý

* **Môi trường:** Cần cài đặt **.NET 8 SDK** (hoặc 7, 6) và một phiên bản **SQL Server** (ví dụ: LocalDB).

* **Về các Packages (Gói):** Bạn **không** cần cài đặt thủ công bất kỳ package nào. Khi bạn chạy `dotnet restore` hoặc `dotnet run`, .NET sẽ tự động đọc file `.csproj` và tải về tất cả các gói phụ thuộc (như Entity Framework, v.v.).

* **Connection String:** Trước khi chạy, hãy mở file `appsettings.json` và đảm bảo chuỗi `DefaultConnection` trỏ đúng đến SQL Server của bạn.

* **Database:** Đây là project Code-First. Sau khi sửa connection string, bạn **bắt buộc** phải chạy lệnh sau trong Terminal để tạo database và "seed" (gieo) 20 sản phẩm mẫu:
    ```bash
    dotnet ef database update
    ```

---

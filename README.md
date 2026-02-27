# AppFindJob – WinForms Job Finder Application

##  Overview
AppFindJob là ứng dụng desktop được xây dựng bằng C# WinForms, mô phỏng hệ thống kết nối Ứng viên và Nhà tuyển dụng. 
Ứng dụng cho phép tìm kiếm công việc, ứng tuyển, quản lý hồ sơ và đặt lịch phỏng vấn.

##  Features

###  Ứng viên
- Đăng ký / Đăng nhập
- Tìm kiếm công việc theo vị trí, tên công việc, mức lương
- Ứng tuyển công việc
- Lưu công việc yêu thích
- Quản lý hồ sơ cá nhân
- Xem và phản hồi lịch hẹn phỏng vấn

###  Nhà tuyển dụng
- Đăng ký / Đăng nhập
- Đăng và quản lý công việc
- Xem danh sách ứng viên đã ứng tuyển
- Đặt lịch hẹn phỏng vấn
- Quản lý ứng viên yêu thích

##  Tech Stack
- C#
- .NET WinForms
- SQL Server
- ADO.NET

##  Database
- File database script: `sql.sql`
- Import file SQL vào SQL Server trước khi chạy chương trình.

##  How to Run
1. Clone repository
2. Mở file `.sln` bằng Visual Studio
3. Import database từ file `sql.sql`
4. Cập nhật lại connection string nếu cần
5. Build và Run project

##  Team Members
- Phạm Quốc Vương
- Nguyễn Anh Dũng
- Nguyễn Đình Liệu

##  My Contribution
- Phát triển giao diện người dùng (UI)
- Xây dựng các chức năng tìm kiếm, ứng tuyển và quản lý lịch hẹn
- Xử lý logic nghiệp vụ và kết nối cơ sở dữ liệu

# 🚗 Car Rental System - Database Setup Guide

## 📋 Tổng quan

Script database hoàn chỉnh cho hệ thống cho thuê xe, bao gồm:
- ✅ Tạo database và tất cả bảng
- ✅ Thiết lập relationships và indexes
- ✅ Seed data mẫu (Users, Owners, Cars, Bookings)
- ✅ Views và Stored Procedures
- ✅ 10 xe mẫu sẵn sàng cho thuê

---

## 🚀 Cách cài đặt

### Bước 1: Mở SQL Server Management Studio (SSMS)

Kết nối đến SQL Server instance của bạn.

### Bước 2: Chạy script

1. Mở file `FullDatabaseSetup.sql`
2. Chọn **Execute** (F5) để chạy toàn bộ script
3. Đợi ~5-10 giây để hoàn thành

### Bước 3: Kiểm tra

Sau khi chạy xong, bạn sẽ thấy:
```
✅ Database setup completed successfully!
📊 Total tables created: 13
👥 Sample users: 5 (1 Admin, 1 Staff, 3 Customers)
🚗 Sample cars: 10 (All Available)
```

### Bước 4: Cập nhật Connection String

Mở file `appsettings.json` trong project và cập nhật:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Thay `YOUR_SERVER_NAME` bằng tên SQL Server của bạn:**
- Ví dụ: `localhost`
- Hoặc: `DESKTOP-ABC123\\SQLEXPRESS`
- Hoặc: `(localdb)\\mssqllocaldb`

---

## 👤 Tài khoản mẫu

### Admin Account
- **Email:** `admin@carrental.com`
- **Password:** `Admin@123`
- **Quyền:** Quản lý toàn bộ hệ thống

### Staff Account
- **Email:** `staff@carrental.com`
- **Password:** `Admin@123`
- **Quyền:** Duyệt xe, quản lý bookings

### Customer Accounts
- **Email:** `customer1@gmail.com` / **Password:** `Admin@123`
- **Email:** `customer2@gmail.com` / **Password:** `Admin@123`
- **Email:** `customer3@gmail.com` / **Password:** `Admin@123`

---

## 🚗 Dữ liệu mẫu

### 10 xe có sẵn:

| STT | Hãng | Model | Biển số | Giá/ngày | Địa điểm |
|-----|------|-------|---------|----------|----------|
| 1 | VinFast | VF3 | 51A-12345 | 800,000đ | Quận 1 |
| 2 | VinFast | VF5 | 51B-23456 | 850,000đ | Quận 3 |
| 3 | Toyota | Fortuner | 59C-34567 | 1,200,000đ | Quận 7 |
| 4 | Toyota | Camry | 51D-45678 | 1,100,000đ | Quận 1 |
| 5 | Toyota | Corolla | 51E-56789 | 750,000đ | Quận 5 |
| 6 | Honda | City | 50F-67890 | 700,000đ | Quận 10 |
| 7 | Honda | CR-V | 51G-78901 | 950,000đ | Q.Bình Thạnh |
| 8 | Mazda | CX-5 | 51H-89012 | 900,000đ | Quận 2 |
| 9 | Mazda | Mazda3 | 51I-90123 | 750,000đ | Q.Tân Bình |
| 10 | Hyundai | Tucson | 51K-01234 | 850,000đ | Quận 6 |

### 4 chủ xe (Owners):
- Phạm Văn Cường - Rating 4.8/5 (45 chuyến)
- Vũ Thị Hoa - Rating 4.9/5 (62 chuyến)
- Đặng Minh Tuấn - Rating 4.7/5 (38 chuyến)
- Hoàng Thu Thảo - Rating 4.6/5 (28 chuyến)

### 3 booking mẫu:
- 1 booking đã hoàn thành (Completed)
- 2 booking đang xác nhận (Confirmed)

### 3 mã giảm giá:
- `WELCOME10` - Giảm 10% cho khách mới
- `YEAR2025` - Giảm 100K chào năm mới
- `LONGTERM` - Giảm 15% thuê dài hạn (7+ ngày)

---

## 📊 Cấu trúc Database

### Bảng chính (13 tables):

1. **Users** - Người dùng (Customers, Staff, Admin)
2. **Owners** - Chủ xe (độc lập với Users)
3. **CarCategories** - Danh mục xe
4. **Cars** - Thông tin xe
5. **CarImages** - Hình ảnh xe
6. **Bookings** - Đơn đặt xe
7. **Payments** - Thanh toán (15% platform fee, 85% owner)
8. **Reviews** - Đánh giá
9. **MaintenanceRecords** - Bảo trì xe
10. **Notifications** - Thông báo
11. **DiscountCodes** - Mã giảm giá

### Views:
- `vw_AvailableCars` - Danh sách xe có sẵn
- `vw_BookingStatistics` - Thống kê booking

### Stored Procedures:
- `sp_GetPopularCars` - Lấy xe phổ biến
- `sp_CalculateOwnerRevenue` - Tính doanh thu chủ xe

---

## 🔧 Kiểm tra sau khi setup

### 1. Kiểm tra bảng:
```sql
USE CarRentalDB;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';
```
Kết quả: 13 bảng

### 2. Kiểm tra xe có sẵn:
```sql
SELECT * FROM vw_AvailableCars;
```
Kết quả: 10 xe

### 3. Kiểm tra users:
```sql
SELECT UserId, FullName, Email, Role FROM Users;
```
Kết quả: 5 users (1 Admin, 1 Staff, 3 Customers)

### 4. Test stored procedure:
```sql
EXEC sp_GetPopularCars @TopN = 5;
```

---

## 🎯 Flow hoàn chỉnh để test

### 1. Đăng ký xe mới
1. Login: `customer1@gmail.com / Admin@123`
2. Click "Đăng ký xe"
3. Điền form 3 bước → Submit
4. Thấy thông báo "Đã nộp đơn thành công"

### 2. Staff duyệt xe
1. Login: `staff@carrental.com / Admin@123`
2. Click menu "Duyệt xe"
3. Thấy xe chờ duyệt → Click "Duyệt"
4. Xe chuyển Status = "Available"

### 3. Customer thuê xe
1. Login: `customer2@gmail.com / Admin@123`
2. Click "Thuê xe" → Chọn xe
3. Chọn ngày → Đặt xe
4. Xe hiện trong "Chuyến của tôi"

### 4. Admin xem báo cáo
1. Login: `admin@carrental.com / Admin@123`
2. Vào Dashboard
3. Xem thống kê tổng quan

---

## ⚠️ Lưu ý quan trọng

### 1. Password mặc định
- Tất cả account đều dùng password: `Admin@123`
- **Nhớ đổi password sau khi deploy production!**

### 2. Connection String
- Kiểm tra tên SQL Server instance
- Đảm bảo SQL Server đang chạy
- Test connection trước khi chạy app

### 3. Image paths
- Database có sẵn image paths: `/images/cars/...`
- Cần có folder `wwwroot/images/cars/` trong project
- Hoặc upload ảnh mới khi đăng ký xe

### 4. Reset database
Nếu muốn reset lại từ đầu:
```sql
USE master;
DROP DATABASE CarRentalDB;
-- Rồi chạy lại FullDatabaseSetup.sql
```

---

## 🆘 Troubleshooting

### Lỗi: "Cannot open database"
**Giải pháp:** Kiểm tra SQL Server đang chạy, connection string đúng

### Lỗi: "Login failed for user"
**Giải pháp:** 
- Dùng Windows Authentication: `Trusted_Connection=True`
- Hoặc dùng SQL Authentication với username/password

### Lỗi: "Database already exists"
**Giải pháp:** Script tự động drop database cũ, nếu vẫn lỗi thì drop manual:
```sql
USE master;
ALTER DATABASE CarRentalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE CarRentalDB;
```

### App không kết nối được
**Giải pháp:**
1. Kiểm tra SQL Server Configuration Manager
2. Enable TCP/IP protocol
3. Restart SQL Server service
4. Check firewall

---

## 📝 Changelog

### Version 1.0 (December 11, 2025)
- ✅ Initial release
- ✅ 13 tables with full relationships
- ✅ 10 sample cars (VinFast, Toyota, Honda, Mazda, Hyundai)
- ✅ 5 user accounts (Admin, Staff, 3 Customers)
- ✅ 4 verified owners
- ✅ Commission model: 15% platform, 85% owner
- ✅ Offline payment tracking

---

## 📞 Support

Nếu gặp vấn đề:
1. Đọc kỹ phần Troubleshooting
2. Check connection string
3. Xem logs trong console khi run app
4. Kiểm tra SQL Server error logs

---

**🎉 Chúc bạn setup thành công!**

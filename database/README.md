# Car Rental System - Database Scripts

## Cách chạy Database

### Phương án 1: Sử dụng SQL Server Management Studio (SSMS)

1. Mở **SQL Server Management Studio**
2. Kết nối đến SQL Server:
   - Server name: `(localdb)\mssqllocaldb` hoặc `.` hoặc `localhost`
   - Authentication: Windows Authentication
3. Mở file `CreateDatabase.sql`
4. Nhấn **Execute** (F5) để tạo database và tables
5. Mở file `SeedData.sql`
6. Nhấn **Execute** (F5) để insert dữ liệu mẫu

### Phương án 2: Sử dụng Command Line

```powershell
# Tạo database và tables
sqlcmd -S (localdb)\mssqllocaldb -i database\CreateDatabase.sql

# Insert seed data
sqlcmd -S (localdb)\mssqllocaldb -i database\SeedData.sql
```

### Phương án 3: Sử dụng Entity Framework (Đã làm rồi)

```powershell
# Đã chạy migration rồi, database đã được tạo
dotnet ef database update --project src/CarRentalSystem.Data --startup-project src/CarRentalSystem.Web
```

## Cấu trúc Database

### Các bảng chính:

1. **Users** - Thông tin người dùng (Admin & Customer)
2. **CarCategories** - Danh mục xe (Sedan, SUV, Luxury, Sports)
3. **Cars** - Thông tin xe
4. **CarImages** - Hình ảnh của xe (nhiều ảnh cho 1 xe)
5. **Bookings** - Đơn đặt xe
6. **Payments** - Thanh toán
7. **Reviews** - Đánh giá
8. **DiscountCodes** - Mã giảm giá
9. **Notifications** - Thông báo
10. **MaintenanceRecords** - Lịch sử bảo trì

## Tại sao tách bảng CarImages?

### Lý do thiết kế:

1. **One-to-Many Relationship**
   - Một xe có nhiều ảnh (ảnh chính, ảnh phụ, ảnh nội thất, ngoại thất)
   - Không giới hạn số lượng ảnh

2. **Flexibility** 
   - Dễ thêm/xóa/sắp xếp ảnh
   - Có thể đánh dấu ảnh chính (IsPrimary)
   - Có thể sắp xếp thứ tự hiển thị (DisplayOrder)

3. **Performance**
   - Khi query danh sách xe, không cần load tất cả ảnh
   - Chỉ load ảnh chính hoặc load theo yêu cầu

4. **Normalization**
   - Tránh lưu trữ lặp lại
   - Tránh NULL values (nếu lưu Image1, Image2, Image3... trong Cars)
   - Dễ bảo trì và mở rộng

### Ví dụ sử dụng:

```csharp
// Lấy xe kèm ảnh chính
var car = await dbContext.Cars
    .Include(c => c.CarImages.Where(img => img.IsPrimary))
    .FirstOrDefaultAsync(c => c.CarId == id);

// Lấy tất cả ảnh của xe theo thứ tự
var images = await dbContext.CarImages
    .Where(img => img.CarId == carId)
    .OrderBy(img => img.DisplayOrder)
    .ToListAsync();
```

## Dữ liệu mẫu

### Users:
- **Admin**: admin@carrental.com / Password123!
- **Customer**: customer@gmail.com / Password123!

### Cars:
- Toyota Camry 2023 - 800,000 VND/day
- Honda CR-V 2022 - 1,200,000 VND/day  
- Mercedes E-Class 2024 - 2,500,000 VND/day

### Discount Codes:
- **WELCOME10** - Giảm 10% (max 200,000 VND)
- **SUMMER2024** - Giảm 150,000 VND

## Kiểm tra Database

```sql
-- Kiểm tra các bảng đã tạo
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';

-- Đếm số dòng trong mỗi bảng
SELECT 
    'CarCategories' as TableName, COUNT(*) as RowCount FROM CarCategories
UNION ALL SELECT 'Users', COUNT(*) FROM Users
UNION ALL SELECT 'Cars', COUNT(*) FROM Cars
UNION ALL SELECT 'CarImages', COUNT(*) FROM CarImages
UNION ALL SELECT 'DiscountCodes', COUNT(*) FROM DiscountCodes;
```

## Connection String

Trong `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CarRentalDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

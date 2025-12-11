# HƯỚNG DẪN CHẠY MIGRATION

## Chạy theo thứ tự:

### 1. Tạo bảng Owners và cập nhật Cars
```bash
sqlcmd -S localhost -d CarRentalDB -i "database\CreateOwnersTableMigration.sql"
```

### 2. Thêm cột Location vào Cars
```bash
sqlcmd -S localhost -d CarRentalDB -i "database\AddLocationToCarsMigration.sql"
```

## Sau đó build project:
```bash
cd src/CarRentalSystem.Web
dotnet build
```

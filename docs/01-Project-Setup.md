# 1️⃣ PROJECT SETUP & ENVIRONMENT

## 📋 Mục Lục
- [Yêu Cầu Hệ Thống](#yêu-cầu-hệ-thống)
- [Cài Đặt Môi Trường](#cài-đặt-môi-trường)
- [Tạo Solution Structure](#tạo-solution-structure)
- [Cấu Hình Projects](#cấu-hình-projects)
- [Kiểm Tra Setup](#kiểm-tra-setup)

---

## ✅ YÊU CẦU HỆ THỐNG

### Phần Mềm Bắt Buộc

| Software | Version | Download Link | Mục đích |
|----------|---------|---------------|----------|
| **.NET SDK** | 8.0+ | [Download](https://dotnet.microsoft.com/download) | Framework chính |
| **Visual Studio 2022** | 17.8+ | [Download](https://visualstudio.microsoft.com/) | IDE |
| **SQL Server** | 2019+ | [Download](https://www.microsoft.com/sql-server) | Database |
| **SSMS** | Latest | [Download](https://docs.microsoft.com/sql/ssms/download) | Database management |
| **Git** | Latest | [Download](https://git-scm.com/) | Version control |

### Visual Studio Workloads

Khi cài Visual Studio, chọn các workloads sau:

```
✅ ASP.NET and web development
✅ Data storage and processing
✅ .NET desktop development (optional)
```

---

## 🔧 CÀI ĐẶT MÔI TRƯỜNG

### Bước 1: Kiểm Tra .NET SDK

Mở **PowerShell** và chạy:

```powershell
# Kiểm tra version .NET
dotnet --version
```

**Output mong đợi:** `8.0.x` hoặc cao hơn

Nếu chưa có, download từ: https://dotnet.microsoft.com/download/dotnet/8.0

### Bước 2: Kiểm Tra SQL Server

```powershell
# Test SQL Server connection
sqlcmd -S localhost -Q "SELECT @@VERSION"

# Hoặc nếu dùng SQL Express
sqlcmd -S localhost\SQLEXPRESS -Q "SELECT @@VERSION"
```

**Nếu lỗi:** Kiểm tra SQL Server service đang chạy:
- Mở **Services** (Win + R > `services.msc`)
- Tìm **SQL Server (MSSQLSERVER)** hoặc **SQL Server (SQLEXPRESS)**
- Right-click > Start nếu chưa chạy

### Bước 3: Cài Đặt Extensions cho VS Code (Optional)

Nếu bạn dùng VS Code thay vì Visual Studio:

```
✅ C# Dev Kit (Microsoft)
✅ SQL Server (mssql)
✅ NuGet Package Manager
✅ GitLens
```

---

## 🏗️ TẠO SOLUTION STRUCTURE

### Bước 1: Tạo Thư Mục Dự Án

```powershell
# Di chuyển đến thư mục làm việc
cd "D:\PRN222"

# Tạo thư mục project
New-Item -ItemType Directory -Path "CarRentalSystem_FinalProject"
cd CarRentalSystem_FinalProject

# Tạo solution
dotnet new sln -n CarRentalSystem
```

### Bước 2: Tạo Thư Mục Src

```powershell
# Tạo thư mục src để chứa các projects
New-Item -ItemType Directory -Path "src"
cd src
```

### Bước 3: Tạo Data Access Layer Project

```powershell
# Tạo class library cho Data Access
dotnet new classlib -n CarRentalSystem.DataAccess -f net8.0

# Quay lại root và add vào solution
cd ..
dotnet sln add src/CarRentalSystem.DataAccess/CarRentalSystem.DataAccess.csproj

# Di chuyển vào project để thêm packages
cd src/CarRentalSystem.DataAccess

# Thêm Entity Framework Core packages
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0

# Quay lại src
cd ..
```

### Bước 4: Tạo Business Logic Layer Project

```powershell
# Tạo class library cho Services
dotnet new classlib -n CarRentalSystem.Services -f net8.0

# Add vào solution
cd ..
dotnet sln add src/CarRentalSystem.Services/CarRentalSystem.Services.csproj

# Add reference đến DataAccess
cd src/CarRentalSystem.Services
dotnet add reference ../CarRentalSystem.DataAccess/CarRentalSystem.DataAccess.csproj

# Thêm packages
dotnet add package AutoMapper --version 13.0.1
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 13.0.1
dotnet add package FluentValidation --version 11.9.0
dotnet add package FluentValidation.DependencyInjectionExtensions --version 11.9.0

cd ..
```

### Bước 5: Tạo Common Library Project

```powershell
# Tạo class library cho Common utilities
dotnet new classlib -n CarRentalSystem.Common -f net8.0

# Add vào solution
cd ..
dotnet sln add src/CarRentalSystem.Common/CarRentalSystem.Common.csproj

cd src
```

### Bước 6: Tạo Web Application Project (Razor Pages)

```powershell
# Tạo web app với Razor Pages
dotnet new webapp -n CarRentalSystem.Web -f net8.0

# Add vào solution
cd ..
dotnet sln add src/CarRentalSystem.Web/CarRentalSystem.Web.csproj

# Add references
cd src/CarRentalSystem.Web
dotnet add reference ../CarRentalSystem.Services/CarRentalSystem.Services.csproj
dotnet add reference ../CarRentalSystem.Common/CarRentalSystem.Common.csproj

# Thêm packages
dotnet add package Microsoft.AspNetCore.SignalR.Client --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add package BCrypt.Net-Next --version 4.0.3

cd ..
```

---

## 📁 CẤU TRÚC THỨ MỤC SAU KHI TẠO

```
CarRentalSystem_FinalProject/
│
├── CarRentalSystem.sln          # Solution file
│
├── src/
│   │
│   ├── CarRentalSystem.Common/              # Shared utilities
│   │   ├── Constants/
│   │   ├── Enums/
│   │   ├── Extensions/
│   │   ├── Helpers/
│   │   └── CarRentalSystem.Common.csproj
│   │
│   ├── CarRentalSystem.DataAccess/          # Data Access Layer
│   │   ├── Data/
│   │   │   └── CarRentalDbContext.cs
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Car.cs
│   │   │   ├── Booking.cs
│   │   │   └── ...
│   │   ├── Repositories/
│   │   │   ├── Interfaces/
│   │   │   │   ├── IRepository.cs
│   │   │   │   ├── ICarRepository.cs
│   │   │   │   └── ...
│   │   │   └── Implementations/
│   │   │       ├── Repository.cs
│   │   │       ├── CarRepository.cs
│   │   │       └── ...
│   │   ├── Configurations/
│   │   └── CarRentalSystem.DataAccess.csproj
│   │
│   ├── CarRentalSystem.Services/            # Business Logic Layer
│   │   ├── DTOs/
│   │   │   ├── CarDTO.cs
│   │   │   ├── BookingDTO.cs
│   │   │   └── ...
│   │   ├── Interfaces/
│   │   │   ├── ICarService.cs
│   │   │   ├── IBookingService.cs
│   │   │   └── ...
│   │   ├── Implementations/
│   │   │   ├── CarService.cs
│   │   │   ├── BookingService.cs
│   │   │   └── ...
│   │   ├── Validators/
│   │   ├── Mappings/
│   │   │   └── MappingProfile.cs
│   │   └── CarRentalSystem.Services.csproj
│   │
│   └── CarRentalSystem.Web/                 # Presentation Layer
│       ├── Pages/
│       │   ├── Account/
│       │   ├── Admin/
│       │   ├── Bookings/
│       │   ├── Cars/
│       │   ├── Dashboard/
│       │   ├── Payments/
│       │   ├── Shared/
│       │   │   ├── _Layout.cshtml
│       │   │   └── _ValidationScriptsPartial.cshtml
│       │   ├── Index.cshtml
│       │   ├── Error.cshtml
│       │   ├── _ViewImports.cshtml
│       │   └── _ViewStart.cshtml
│       ├── wwwroot/
│       │   ├── css/
│       │   ├── js/
│       │   ├── images/
│       │   └── lib/
│       ├── Hubs/
│       │   └── NotificationHub.cs
│       ├── Filters/
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       ├── Program.cs
│       └── CarRentalSystem.Web.csproj
│
├── docs/                         # Documentation
│   ├── README.md
│   ├── 01-Project-Setup.md
│   └── ...
│
└── scripts/                      # Database scripts
    └── DatabaseSetup.sql
```

---

## 🎯 TẠO CẤU TRÚC THƯ MỤC CHI TIẾT

### Trong CarRentalSystem.Common

```powershell
cd "D:\PRN222\CarRentalSystem_FinalProject\src\CarRentalSystem.Common"

# Tạo các thư mục
New-Item -ItemType Directory -Path "Constants"
New-Item -ItemType Directory -Path "Enums"
New-Item -ItemType Directory -Path "Extensions"
New-Item -ItemType Directory -Path "Helpers"
```

### Trong CarRentalSystem.DataAccess

```powershell
cd ..\CarRentalSystem.DataAccess

# Tạo các thư mục
New-Item -ItemType Directory -Path "Data"
New-Item -ItemType Directory -Path "Entities"
New-Item -ItemType Directory -Path "Repositories\Interfaces"
New-Item -ItemType Directory -Path "Repositories\Implementations"
New-Item -ItemType Directory -Path "Configurations"

# Xóa file Class1.cs mặc định
Remove-Item "Class1.cs" -ErrorAction SilentlyContinue
```

### Trong CarRentalSystem.Services

```powershell
cd ..\CarRentalSystem.Services

# Tạo các thư mục
New-Item -ItemType Directory -Path "DTOs"
New-Item -ItemType Directory -Path "Interfaces"
New-Item -ItemType Directory -Path "Implementations"
New-Item -ItemType Directory -Path "Validators"
New-Item -ItemType Directory -Path "Mappings"

# Xóa file Class1.cs mặc định
Remove-Item "Class1.cs" -ErrorAction SilentlyContinue
```

### Trong CarRentalSystem.Web

```powershell
cd ..\CarRentalSystem.Web

# Tạo các thư mục bổ sung
New-Item -ItemType Directory -Path "Pages\Account"
New-Item -ItemType Directory -Path "Pages\Admin"
New-Item -ItemType Directory -Path "Pages\Bookings"
New-Item -ItemType Directory -Path "Pages\Cars"
New-Item -ItemType Directory -Path "Pages\Dashboard"
New-Item -ItemType Directory -Path "Pages\Payments"
New-Item -ItemType Directory -Path "Hubs"
New-Item -ItemType Directory -Path "Filters"
New-Item -ItemType Directory -Path "wwwroot\images\cars"
New-Item -ItemType Directory -Path "wwwroot\images\users"
```

### Tạo Thư Mục Docs và Scripts (ở root)

```powershell
cd ..\..

# Tạo thư mục docs
New-Item -ItemType Directory -Path "docs"

# Tạo thư mục scripts
New-Item -ItemType Directory -Path "scripts"
```

---

## ⚙️ CẤU HÌNH PROJECTS

### 1. Cấu Hình Connection String

**File:** `src/CarRentalSystem.Web/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "AllowedHosts": "*",
  "AppSettings": {
    "JwtSecret": "YourSuperSecretKeyForJWTToken123456789",
    "JwtExpirationDays": 7,
    "MaxUploadSizeMB": 5
  }
}
```

**File:** `src/CarRentalSystem.Web/appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarRentalDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

### 2. Tạo File Enums

**File:** `src/CarRentalSystem.Common/Enums/UserRole.cs`

```csharp
namespace CarRentalSystem.Common.Enums
{
    public enum UserRole
    {
        Customer,
        Staff,
        Admin
    }
}
```

**File:** `src/CarRentalSystem.Common/Enums/BookingStatus.cs`

```csharp
namespace CarRentalSystem.Common.Enums
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        InProgress,
        Completed,
        Cancelled
    }
}
```

**File:** `src/CarRentalSystem.Common/Enums/CarStatus.cs`

```csharp
namespace CarRentalSystem.Common.Enums
{
    public enum CarStatus
    {
        Available,
        Rented,
        Maintenance,
        Reserved
    }
}
```

### 3. Tạo File Constants

**File:** `src/CarRentalSystem.Common/Constants/AppConstants.cs`

```csharp
namespace CarRentalSystem.Common.Constants
{
    public static class AppConstants
    {
        public const string DateFormat = "dd/MM/yyyy";
        public const string DateTimeFormat = "dd/MM/yyyy HH:mm";
        
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;
        
        public const decimal TaxRate = 0.10m; // 10% VAT
        
        public const int MinRentalDays = 1;
        public const int MaxRentalDays = 30;
    }
    
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string Staff = "Staff";
        public const string Customer = "Customer";
    }
}
```

---

## ✅ KIỂM TRA SETUP

### Bước 1: Build Solution

```powershell
# Di chuyển về root của solution
cd "D:\PRN222\CarRentalSystem_FinalProject"

# Build toàn bộ solution
dotnet build
```

**Output mong đợi:**
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Bước 2: Kiểm Tra Dependencies

```powershell
# Kiểm tra packages trong DataAccess
cd src/CarRentalSystem.DataAccess
dotnet list package

# Kiểm tra packages trong Services
cd ../CarRentalSystem.Services
dotnet list package

# Kiểm tra packages trong Web
cd ../CarRentalSystem.Web
dotnet list package
```

### Bước 3: Test Run Web Application

```powershell
cd "D:\PRN222\CarRentalSystem_FinalProject\src\CarRentalSystem.Web"

# Chạy ứng dụng
dotnet run
```

**Output mong đợi:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5001
```

Mở browser và truy cập: `https://localhost:7001`

---

## 🐛 TROUBLESHOOTING

### Lỗi: "SDK not found"

```powershell
# Cài lại .NET SDK
# Download từ: https://dotnet.microsoft.com/download/dotnet/8.0

# Verify sau khi cài
dotnet --version
```

### Lỗi: "Could not connect to SQL Server"

**Giải pháp 1:** Kiểm tra SQL Server service

```powershell
# Mở Services
services.msc

# Tìm và start: SQL Server (MSSQLSERVER) hoặc SQL Server (SQLEXPRESS)
```

**Giải pháp 2:** Sửa connection string

Nếu dùng SQL Express, sửa connection string thành:
```
Server=localhost\SQLEXPRESS;Database=CarRentalDB;...
```

### Lỗi: "Port already in use"

Sửa port trong `launchSettings.json`:

**File:** `src/CarRentalSystem.Web/Properties/launchSettings.json`

```json
{
  "profiles": {
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

Đổi `7001` và `5001` thành port khác nếu cần.

---

## 📝 CHECKLIST

Đánh dấu khi hoàn thành:

- [ ] ✅ Đã cài .NET SDK 8.0
- [ ] ✅ Đã cài Visual Studio 2022
- [ ] ✅ Đã cài SQL Server
- [ ] ✅ Đã cài SSMS
- [ ] ✅ Đã test `dotnet --version`
- [ ] ✅ Đã test kết nối SQL Server
- [ ] ✅ Đã tạo solution
- [ ] ✅ Đã tạo 4 projects (Common, DataAccess, Services, Web)
- [ ] ✅ Đã thêm packages cần thiết
- [ ] ✅ Đã tạo cấu trúc thư mục
- [ ] ✅ Đã cấu hình connection string
- [ ] ✅ Đã build thành công
- [ ] ✅ Đã test run web app

---

## 🎯 TIẾP THEO

Sau khi hoàn thành setup, chuyển sang:

👉 **[02-Database-Design.md](./02-Database-Design.md)** - Thiết kế và tạo database

---

**Estimated Time:** 30-45 phút  
**Difficulty:** ⭐ Easy

💡 **Tip:** Lưu lại tất cả commands trong một file `.txt` để dễ tham khảo sau này!

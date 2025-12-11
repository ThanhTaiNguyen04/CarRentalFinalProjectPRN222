# 🚗 Car Rental System - PRN222 Final Project

## 📁 Project Structure

```
CarRentalSystem_FinalProject/
├── docs/                                   # 📚 Complete Documentation
│   ├── README.md                          # Documentation hub
│   ├── 01-Project-Setup.md
│   ├── 02-Database-Design.md
│   ├── 03-Data-Access-Layer.md
│   ├── 04-Business-Logic-Layer.md
│   ├── 05-Presentation-Layer.md
│   ├── 06-SignalR-Implementation.md
│   ├── 07-UI-Design-Guide.md
│   └── 08-Business-Flows.md
│
├── src/                                    # 💻 Source Code
│   ├── CarRentalSystem.Data/              # 🗄️ Data Access Layer
│   │   ├── Entities/                      # Entity models
│   │   ├── Repositories/                  # Repository pattern
│   │   │   └── Interfaces/
│   │   └── CarRentalDbContext.cs          # EF Core DbContext
│   │
│   ├── CarRentalSystem.Services/          # 💼 Business Logic Layer
│   │   ├── Services/                      # Service implementations
│   │   ├── Interfaces/                    # Service interfaces
│   │   ├── DTOs/                          # Data Transfer Objects
│   │   └── MappingProfile.cs              # AutoMapper configuration
│   │
│   └── CarRentalSystem.Web/               # 🌐 Presentation Layer
│       ├── Pages/                         # Razor Pages
│       │   ├── Account/                   # Login, Register
│       │   ├── Cars/                      # Car browsing
│       │   ├── Bookings/                  # Booking management
│       │   ├── Payments/                  # Payment processing
│       │   ├── Dashboard/                 # Admin dashboard
│       │   └── Shared/                    # Layouts
│       ├── Hubs/                          # SignalR hubs
│       ├── wwwroot/                       # Static files
│       │   ├── css/                       # Stylesheets
│       │   ├── js/                        # JavaScript
│       │   └── images/                    # Images
│       └── Program.cs                     # App startup
│
└── CarRentalSystem.sln                    # Solution file
```

## 🏗️ Architecture

**3-Layer Architecture:**
- **Presentation Layer** → CarRentalSystem.Web (Razor Pages)
- **Business Logic Layer** → CarRentalSystem.Services (Services, DTOs)
- **Data Access Layer** → CarRentalSystem.Data (Entities, Repositories)

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- SQL Server 2019+
- Visual Studio 2022 hoặc VS Code

### Setup Steps

1. **Clone repository**
   ```bash
   git clone <repository-url>
   cd CarRentalSystem_FinalProject
   ```

2. **Build solution**
   ```bash
   dotnet build
   ```

3. **Update connection string**
   Edit `src/CarRentalSystem.Web/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=CarRentalDB;..."
     }
   }
   ```

4. **Create database** (sau khi có migration)
   ```bash
   cd src/CarRentalSystem.Web
   dotnet ef database update
   ```

5. **Run application**
   ```bash
   dotnet run --project src/CarRentalSystem.Web
   ```

6. **Open browser**
   ```
   https://localhost:5001
   ```

## 📖 Documentation

Xem thư mục `docs/` để có hướng dẫn chi tiết:
- [Documentation Hub](./docs/README.md) - Bắt đầu từ đây

## 🛠️ Tech Stack

- **Backend:** ASP.NET Core 8.0, C#
- **Frontend:** Razor Pages, Bootstrap 5, jQuery
- **Database:** SQL Server, Entity Framework Core 8.0
- **Real-time:** SignalR
- **Authentication:** Session-based
- **Mapping:** AutoMapper
- **Security:** BCrypt.Net

## ✨ Features

✅ User authentication & authorization  
✅ Car browsing & search with filters  
✅ Booking management  
✅ Payment processing with discount codes  
✅ Admin dashboard with statistics  
✅ Real-time notifications (SignalR)  
✅ Review & rating system  
✅ Responsive design  

## 👥 Team

PRN222 Final Project - FPT University

## 📄 License

Educational project for PRN222 course.

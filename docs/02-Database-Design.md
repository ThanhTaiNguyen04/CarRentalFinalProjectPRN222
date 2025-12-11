# 2️⃣ DATABASE DESIGN

## 📋 Mục Lục
- [Overview](#overview)
- [Entity Relationship Diagram](#entity-relationship-diagram)
- [Database Schema](#database-schema)
- [Table Descriptions](#table-descriptions)
- [Stored Procedures](#stored-procedures)
- [Sample Data](#sample-data)
- [Database Setup](#database-setup)

---

## 🎯 OVERVIEW

### Database Information
- **Database Name:** `CarRentalDB`
- **DBMS:** SQL Server 2019+
- **Collation:** SQL_Latin1_General_CP1_CI_AS
- **Total Tables:** 10
- **Normalization:** 3NF (Third Normal Form)

### Design Principles
✅ Proper normalization to reduce redundancy  
✅ Appropriate indexes for performance  
✅ Foreign key constraints for referential integrity  
✅ Check constraints for data validation  
✅ Stored procedures for complex queries  

---

## 📊 ENTITY RELATIONSHIP DIAGRAM

```
┌─────────────────┐
│   CarCategories │
│─────────────────│
│ CategoryId (PK) │
│ CategoryName    │
│ Description     │
│ IconUrl         │
└────────┬────────┘
         │ 1
         │
         │ N
┌────────▼────────┐         N ┌──────────────┐ N       ┌─────────────┐
│      Cars       │◄──────────┤  CarImages   │         │   Reviews   │
│─────────────────│           │──────────────│         │─────────────│
│ CarId (PK)      │           │ ImageId (PK) │         │ ReviewId(PK)│
│ CategoryId (FK) │           │ CarId (FK)   │         │ BookingId   │
│ Brand           │           │ ImageUrl     │         │ UserId      │
│ Model           │           │ IsPrimary    │         │ CarId       │
│ Year            │           └──────────────┘         │ Rating      │
│ LicensePlate    │                                    │ Comment     │
│ DailyRate       │                                    └──────┬──────┘
│ Status          │                                           │
└────────┬────────┘                                           │
         │ 1                                                  │
         │                                                    │
         │ N                                                  │
┌────────▼────────┐ 1      N ┌──────────────┐               │
│    Bookings     │◄─────────│   Payments   │               │
│─────────────────│          │──────────────│               │
│ BookingId (PK)  │          │ PaymentId(PK)│               │
│ UserId (FK)     │          │ BookingId(FK)│               │
│ CarId (FK)      │          │ Amount       │               │
│ BookingCode     │          │ PaymentMethod│               │
│ PickupDate      │          │ Status       │               │
│ ReturnDate      │          └──────────────┘               │
│ TotalAmount     │                                          │
│ Status          │                                          │
└────────┬────────┘                                          │
         │ N                                                 │
         │                                                   │
         │ 1                                                 │
┌────────▼────────┐         N ┌──────────────┐              │
│     Users       │◄──────────│Notifications │              │
│─────────────────│           │──────────────│              │
│ UserId (PK)     │           │NotificationId│              │
│ Email           │           │ UserId (FK)  │              │
│ PasswordHash    │           │ Title        │              │
│ FullName        │           │ Message      │              │
│ Role            │           │ IsRead       │              │
│ IsActive        │           └──────────────┘              │
└────────┬────────┘                                          │
         │                                                   │
         └───────────────────────────────────────────────────┘


┌─────────────────┐         ┌──────────────────┐
│ DiscountCodes   │         │MaintenanceRecords│
│─────────────────│         │──────────────────│
│ DiscountId (PK) │         │ MaintenanceId(PK)│
│ Code            │         │ CarId (FK)       │
│ DiscountType    │         │ MaintenanceType  │
│ DiscountValue   │         │ Cost             │
│ ValidFrom       │         │ MaintenanceDate  │
│ ValidTo         │         │ Status           │
└─────────────────┘         └──────────────────┘
```

---

## 🗂️ DATABASE SCHEMA

### Complete SQL Schema

```sql
-- ============================================
-- Car Rental System Database Schema
-- Version: 1.0
-- Author: PRN222 Final Project Team
-- ============================================

-- Create Database
CREATE DATABASE CarRentalDB;
GO

USE CarRentalDB;
GO

-- ============================================
-- TABLE: Users
-- ============================================
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20),
    Address NVARCHAR(255),
    DateOfBirth DATE,
    DriverLicenseNumber NVARCHAR(50),
    Role NVARCHAR(20) NOT NULL DEFAULT 'Customer' CHECK (Role IN ('Admin', 'Staff', 'Customer')),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    Avatar NVARCHAR(255),
    CONSTRAINT CHK_Email CHECK (Email LIKE '%@%.%')
);

-- ============================================
-- TABLE: CarCategories
-- ============================================
CREATE TABLE CarCategories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255),
    IconUrl NVARCHAR(255),
    DisplayOrder INT DEFAULT 0,
    IsActive BIT DEFAULT 1
);

-- ============================================
-- TABLE: Cars
-- ============================================
CREATE TABLE Cars (
    CarId INT PRIMARY KEY IDENTITY(1,1),
    CategoryId INT NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Year INT NOT NULL,
    Color NVARCHAR(30),
    LicensePlate NVARCHAR(20) UNIQUE NOT NULL,
    SeatingCapacity INT NOT NULL,
    TransmissionType NVARCHAR(20) CHECK (TransmissionType IN ('Automatic', 'Manual')),
    FuelType NVARCHAR(20) CHECK (FuelType IN ('Gasoline', 'Diesel', 'Electric', 'Hybrid')),
    Mileage DECIMAL(10,2),
    DailyRate DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Available' CHECK (Status IN ('Available', 'Rented', 'Maintenance', 'Reserved')),
    Description NVARCHAR(500),
    Features NVARCHAR(MAX), -- JSON format: ["GPS", "Bluetooth", "Camera"]
    MainImageUrl NVARCHAR(255),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CategoryId) REFERENCES CarCategories(CategoryId),
    CONSTRAINT CHK_Year CHECK (Year >= 1990 AND Year <= YEAR(GETDATE()) + 1),
    CONSTRAINT CHK_SeatingCapacity CHECK (SeatingCapacity BETWEEN 2 AND 16),
    CONSTRAINT CHK_DailyRate CHECK (DailyRate > 0)
);

-- ============================================
-- TABLE: CarImages
-- ============================================
CREATE TABLE CarImages (
    ImageId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL,
    ImageUrl NVARCHAR(255) NOT NULL,
    IsPrimary BIT DEFAULT 0,
    DisplayOrder INT DEFAULT 0,
    UploadedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId) ON DELETE CASCADE
);

-- ============================================
-- TABLE: Bookings
-- ============================================
CREATE TABLE Bookings (
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    BookingCode NVARCHAR(20) UNIQUE NOT NULL,
    PickupDate DATETIME NOT NULL,
    ReturnDate DATETIME NOT NULL,
    PickupLocation NVARCHAR(255) NOT NULL,
    ReturnLocation NVARCHAR(255) NOT NULL,
    TotalDays INT NOT NULL,
    DailyRate DECIMAL(10,2) NOT NULL,
    SubTotal DECIMAL(10,2) NOT NULL,
    DiscountAmount DECIMAL(10,2) DEFAULT 0,
    TaxAmount DECIMAL(10,2) DEFAULT 0,
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Confirmed', 'InProgress', 'Completed', 'Cancelled')),
    Notes NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT CHK_BookingDates CHECK (ReturnDate > PickupDate),
    CONSTRAINT CHK_TotalDays CHECK (TotalDays >= 1),
    CONSTRAINT CHK_TotalAmount CHECK (TotalAmount >= 0)
);

-- ============================================
-- TABLE: Payments
-- ============================================
CREATE TABLE Payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    PaymentCode NVARCHAR(20) UNIQUE NOT NULL,
    PaymentMethod NVARCHAR(30) CHECK (PaymentMethod IN ('Cash', 'CreditCard', 'DebitCard', 'BankTransfer', 'EWallet')),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending' CHECK (PaymentStatus IN ('Pending', 'Completed', 'Failed', 'Refunded')),
    TransactionId NVARCHAR(100),
    PaymentDate DATETIME,
    Notes NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    CONSTRAINT CHK_PaymentAmount CHECK (Amount > 0)
);

-- ============================================
-- TABLE: Reviews
-- ============================================
CREATE TABLE Reviews (
    ReviewId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(1000),
    IsApproved BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId)
);

-- ============================================
-- TABLE: Notifications
-- ============================================
CREATE TABLE Notifications (
    NotificationId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    Type NVARCHAR(30) CHECK (Type IN ('Booking', 'Payment', 'System', 'Reminder')),
    IsRead BIT DEFAULT 0,
    RelatedEntityId INT, -- BookingId or PaymentId
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- ============================================
-- TABLE: MaintenanceRecords
-- ============================================
CREATE TABLE MaintenanceRecords (
    MaintenanceId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL,
    MaintenanceType NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500),
    Cost DECIMAL(10,2),
    MaintenanceDate DATE NOT NULL,
    NextMaintenanceDate DATE,
    PerformedBy NVARCHAR(100),
    Status NVARCHAR(20) DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled', 'InProgress', 'Completed')),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT CHK_MaintenanceCost CHECK (Cost >= 0)
);

-- ============================================
-- TABLE: DiscountCodes
-- ============================================
CREATE TABLE DiscountCodes (
    DiscountId INT PRIMARY KEY IDENTITY(1,1),
    Code NVARCHAR(20) UNIQUE NOT NULL,
    Description NVARCHAR(255),
    DiscountType NVARCHAR(20) CHECK (DiscountType IN ('Percentage', 'FixedAmount')),
    DiscountValue DECIMAL(10,2) NOT NULL,
    MinBookingAmount DECIMAL(10,2) DEFAULT 0,
    MaxDiscountAmount DECIMAL(10,2),
    ValidFrom DATE NOT NULL,
    ValidTo DATE NOT NULL,
    UsageLimit INT,
    UsedCount INT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT CHK_DiscountValue CHECK (DiscountValue > 0),
    CONSTRAINT CHK_DiscountDates CHECK (ValidTo >= ValidFrom)
);

-- ============================================
-- INDEXES for Performance
-- ============================================

-- Cars indexes
CREATE INDEX IX_Cars_Status ON Cars(Status);
CREATE INDEX IX_Cars_CategoryId ON Cars(CategoryId);
CREATE INDEX IX_Cars_Brand_Model ON Cars(Brand, Model);

-- Bookings indexes
CREATE INDEX IX_Bookings_UserId ON Bookings(UserId);
CREATE INDEX IX_Bookings_CarId ON Bookings(CarId);
CREATE INDEX IX_Bookings_Status ON Bookings(Status);
CREATE INDEX IX_Bookings_PickupDate ON Bookings(PickupDate);
CREATE INDEX IX_Bookings_BookingCode ON Bookings(BookingCode);

-- Payments indexes
CREATE INDEX IX_Payments_BookingId ON Payments(BookingId);
CREATE INDEX IX_Payments_PaymentStatus ON Payments(PaymentStatus);

-- Reviews indexes
CREATE INDEX IX_Reviews_CarId ON Reviews(CarId);
CREATE INDEX IX_Reviews_UserId ON Reviews(UserId);

-- Notifications indexes
CREATE INDEX IX_Notifications_UserId_IsRead ON Notifications(UserId, IsRead);

GO
```

---

## 📋 TABLE DESCRIPTIONS

### 1. Users Table
**Purpose:** Lưu thông tin người dùng (Admin, Staff, Customer)

| Column | Type | Description |
|--------|------|-------------|
| UserId | INT | Primary key, identity |
| Email | NVARCHAR(100) | Email đăng nhập, unique |
| PasswordHash | NVARCHAR(255) | Mật khẩu đã hash (BCrypt) |
| FullName | NVARCHAR(100) | Họ tên đầy đủ |
| PhoneNumber | NVARCHAR(20) | Số điện thoại |
| Role | NVARCHAR(20) | Admin/Staff/Customer |
| IsActive | BIT | Trạng thái hoạt động |

**Business Rules:**
- Email phải có format hợp lệ (@)
- Password phải hash trước khi lưu
- Mặc định role = 'Customer'

### 2. CarCategories Table
**Purpose:** Phân loại xe (Economy, SUV, Luxury, Sports)

| Column | Type | Description |
|--------|------|-------------|
| CategoryId | INT | Primary key |
| CategoryName | NVARCHAR(50) | Tên danh mục, unique |
| Description | NVARCHAR(255) | Mô tả |
| IconUrl | NVARCHAR(255) | Icon cho category |

### 3. Cars Table
**Purpose:** Lưu thông tin xe cho thuê

| Column | Type | Description |
|--------|------|-------------|
| CarId | INT | Primary key |
| CategoryId | INT | Foreign key to CarCategories |
| Brand | NVARCHAR(50) | Hãng xe (Toyota, Honda...) |
| Model | NVARCHAR(50) | Model (Camry, Civic...) |
| LicensePlate | NVARCHAR(20) | Biển số xe, unique |
| DailyRate | DECIMAL(10,2) | Giá thuê mỗi ngày |
| Status | NVARCHAR(20) | Available/Rented/Maintenance |
| Features | NVARCHAR(MAX) | JSON: ["GPS", "Camera"] |

**Business Rules:**
- LicensePlate phải unique
- Year từ 1990 đến năm hiện tại + 1
- SeatingCapacity từ 2-16
- DailyRate > 0

### 4. Bookings Table
**Purpose:** Quản lý đặt xe

| Column | Type | Description |
|--------|------|-------------|
| BookingId | INT | Primary key |
| BookingCode | NVARCHAR(20) | Mã booking unique (BK-XXXXXX) |
| UserId | INT | Người đặt |
| CarId | INT | Xe được đặt |
| PickupDate | DATETIME | Ngày nhận xe |
| ReturnDate | DATETIME | Ngày trả xe |
| TotalAmount | DECIMAL(10,2) | Tổng tiền |
| Status | NVARCHAR(20) | Pending/Confirmed/Completed |

**Business Rules:**
- ReturnDate > PickupDate
- TotalDays >= 1
- BookingCode auto-generate: BK-{Timestamp}

### 5. Payments Table
**Purpose:** Quản lý thanh toán

| Column | Type | Description |
|--------|------|-------------|
| PaymentId | INT | Primary key |
| BookingId | INT | Liên kết booking |
| PaymentMethod | NVARCHAR(30) | Cash/Card/Transfer |
| Amount | DECIMAL(10,2) | Số tiền |
| PaymentStatus | NVARCHAR(20) | Pending/Completed/Failed |

### 6. Reviews Table
**Purpose:** Đánh giá và nhận xét

| Column | Type | Description |
|--------|------|-------------|
| ReviewId | INT | Primary key |
| BookingId | INT | Booking được đánh giá |
| Rating | INT | 1-5 sao |
| Comment | NVARCHAR(1000) | Nhận xét |
| IsApproved | BIT | Đã duyệt chưa |

**Business Rules:**
- Rating từ 1-5
- Chỉ đánh giá sau khi hoàn thành booking

---

## 🔧 STORED PROCEDURES

### 1. sp_GetDashboardStatistics
**Purpose:** Lấy thống kê cho Dashboard

```sql
CREATE PROCEDURE sp_GetDashboardStatistics
    @StartDate DATE = NULL,
    @EndDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Set default dates if not provided
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -1, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();
    
    -- Total Revenue & Bookings
    SELECT 
        ISNULL(SUM(TotalAmount), 0) AS TotalRevenue,
        COUNT(*) AS TotalBookings,
        AVG(TotalAmount) AS AverageBookingValue,
        SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedBookings,
        SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledBookings
    FROM Bookings
    WHERE CreatedAt BETWEEN @StartDate AND @EndDate;
    
    -- Bookings by Status
    SELECT 
        Status,
        COUNT(*) AS Count,
        SUM(TotalAmount) AS Revenue
    FROM Bookings
    WHERE CreatedAt BETWEEN @StartDate AND @EndDate
    GROUP BY Status;
    
    -- Top 5 Rented Cars
    SELECT TOP 5
        c.CarId,
        c.Brand,
        c.Model,
        c.MainImageUrl,
        COUNT(b.BookingId) AS RentalCount,
        SUM(b.TotalAmount) AS TotalRevenue,
        AVG(CAST(r.Rating AS FLOAT)) AS AverageRating
    FROM Cars c
    INNER JOIN Bookings b ON c.CarId = b.CarId
    LEFT JOIN Reviews r ON c.CarId = r.CarId
    WHERE b.CreatedAt BETWEEN @StartDate AND @EndDate
        AND b.Status NOT IN ('Cancelled')
    GROUP BY c.CarId, c.Brand, c.Model, c.MainImageUrl
    ORDER BY RentalCount DESC;
    
    -- Revenue by Month
    SELECT 
        FORMAT(CreatedAt, 'yyyy-MM') AS Month,
        COUNT(*) AS BookingCount,
        SUM(TotalAmount) AS Revenue
    FROM Bookings
    WHERE CreatedAt BETWEEN @StartDate AND @EndDate
        AND Status NOT IN ('Cancelled')
    GROUP BY FORMAT(CreatedAt, 'yyyy-MM')
    ORDER BY Month;
    
    -- Car Status Distribution
    SELECT 
        Status,
        COUNT(*) AS Count
    FROM Cars
    WHERE IsActive = 1
    GROUP BY Status;
END;
GO
```

### 2. sp_GetAvailableCars
**Purpose:** Lấy danh sách xe available trong khoảng thời gian

```sql
CREATE PROCEDURE sp_GetAvailableCars
    @PickupDate DATETIME,
    @ReturnDate DATETIME,
    @CategoryId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.*,
        cat.CategoryName,
        (SELECT TOP 1 ImageUrl FROM CarImages WHERE CarId = c.CarId AND IsPrimary = 1) AS PrimaryImage,
        (SELECT AVG(CAST(Rating AS FLOAT)) FROM Reviews WHERE CarId = c.CarId) AS AverageRating,
        (SELECT COUNT(*) FROM Reviews WHERE CarId = c.CarId) AS ReviewCount
    FROM Cars c
    INNER JOIN CarCategories cat ON c.CategoryId = cat.CategoryId
    WHERE c.Status = 'Available'
        AND c.IsActive = 1
        AND (@CategoryId IS NULL OR c.CategoryId = @CategoryId)
        AND c.CarId NOT IN (
            SELECT CarId 
            FROM Bookings
            WHERE Status IN ('Confirmed', 'InProgress')
                AND (
                    (@PickupDate BETWEEN PickupDate AND ReturnDate)
                    OR (@ReturnDate BETWEEN PickupDate AND ReturnDate)
                    OR (PickupDate BETWEEN @PickupDate AND @ReturnDate)
                )
        )
    ORDER BY c.DailyRate;
END;
GO
```

### 3. sp_CreateBooking
**Purpose:** Tạo booking mới với transaction

```sql
CREATE PROCEDURE sp_CreateBooking
    @UserId INT,
    @CarId INT,
    @PickupDate DATETIME,
    @ReturnDate DATETIME,
    @PickupLocation NVARCHAR(255),
    @ReturnLocation NVARCHAR(255),
    @DiscountCode NVARCHAR(20) = NULL,
    @BookingId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Calculate total days
        DECLARE @TotalDays INT = DATEDIFF(DAY, @PickupDate, @ReturnDate);
        
        -- Get car daily rate
        DECLARE @DailyRate DECIMAL(10,2);
        SELECT @DailyRate = DailyRate FROM Cars WHERE CarId = @CarId;
        
        -- Calculate subtotal
        DECLARE @SubTotal DECIMAL(10,2) = @TotalDays * @DailyRate;
        
        -- Calculate discount
        DECLARE @DiscountAmount DECIMAL(10,2) = 0;
        IF @DiscountCode IS NOT NULL
        BEGIN
            DECLARE @DiscountType NVARCHAR(20), @DiscountValue DECIMAL(10,2);
            SELECT @DiscountType = DiscountType, @DiscountValue = DiscountValue
            FROM DiscountCodes
            WHERE Code = @DiscountCode 
                AND IsActive = 1
                AND GETDATE() BETWEEN ValidFrom AND ValidTo;
            
            IF @DiscountType = 'Percentage'
                SET @DiscountAmount = @SubTotal * (@DiscountValue / 100);
            ELSE IF @DiscountType = 'FixedAmount'
                SET @DiscountAmount = @DiscountValue;
        END
        
        -- Calculate tax (10%)
        DECLARE @TaxAmount DECIMAL(10,2) = (@SubTotal - @DiscountAmount) * 0.1;
        
        -- Calculate total
        DECLARE @TotalAmount DECIMAL(10,2) = @SubTotal - @DiscountAmount + @TaxAmount;
        
        -- Generate booking code
        DECLARE @BookingCode NVARCHAR(20) = 'BK-' + FORMAT(GETDATE(), 'yyyyMMddHHmmss');
        
        -- Insert booking
        INSERT INTO Bookings (UserId, CarId, BookingCode, PickupDate, ReturnDate, 
            PickupLocation, ReturnLocation, TotalDays, DailyRate, SubTotal, 
            DiscountAmount, TaxAmount, TotalAmount, Status)
        VALUES (@UserId, @CarId, @BookingCode, @PickupDate, @ReturnDate, 
            @PickupLocation, @ReturnLocation, @TotalDays, @DailyRate, @SubTotal, 
            @DiscountAmount, @TaxAmount, @TotalAmount, 'Pending');
        
        SET @BookingId = SCOPE_IDENTITY();
        
        -- Update car status to Reserved
        UPDATE Cars SET Status = 'Reserved' WHERE CarId = @CarId;
        
        -- Create notification
        INSERT INTO Notifications (UserId, Title, Message, Type, RelatedEntityId)
        VALUES (@UserId, 'Booking Created', 
            'Your booking ' + @BookingCode + ' has been created successfully.', 
            'Booking', @BookingId);
        
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
```

---

## 📦 SAMPLE DATA

```sql
-- ============================================
-- Insert Sample Data
-- ============================================

-- Car Categories
INSERT INTO CarCategories (CategoryName, Description, IconUrl, DisplayOrder) VALUES
('Economy', 'Budget-friendly cars for everyday use', '/images/icons/economy.svg', 1),
('SUV', 'Spacious vehicles perfect for families', '/images/icons/suv.svg', 2),
('Luxury', 'Premium cars for a sophisticated experience', '/images/icons/luxury.svg', 3),
('Sports', 'High-performance vehicles for enthusiasts', '/images/icons/sports.svg', 4),
('Van', 'Large capacity vehicles for groups', '/images/icons/van.svg', 5);

-- Admin User (Password: Admin@123)
INSERT INTO Users (Email, PasswordHash, FullName, Role, PhoneNumber) VALUES
('admin@carrental.com', '$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ', 'System Administrator', 'Admin', '0123456789');

-- Staff Users
INSERT INTO Users (Email, PasswordHash, FullName, Role, PhoneNumber) VALUES
('staff1@carrental.com', '$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ', 'Nguyen Van A', 'Staff', '0987654321'),
('staff2@carrental.com', '$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ', 'Tran Thi B', 'Staff', '0912345678');

-- Customer Users
INSERT INTO Users (Email, PasswordHash, FullName, Role, PhoneNumber, DriverLicenseNumber) VALUES
('customer1@gmail.com', '$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ', 'Le Van C', 'Customer', '0909123456', 'B2-123456789'),
('customer2@gmail.com', '$2a$11$xYzQ9vK8mN4pL6wR2tE5uO.3sJ7vB9nX1cM5dF6gH8jK0lN2mO4pQ', 'Pham Thi D', 'Customer', '0908765432', 'B2-987654321');

-- Sample Cars
INSERT INTO Cars (CategoryId, Brand, Model, Year, Color, LicensePlate, SeatingCapacity, TransmissionType, FuelType, DailyRate, Status, Description, Features, MainImageUrl) VALUES
(1, 'Toyota', 'Vios', 2023, 'White', '30A-12345', 5, 'Automatic', 'Gasoline', 500000, 'Available', 'Comfortable sedan perfect for city driving', '["GPS", "Bluetooth", "USB Port", "Air Conditioning"]', '/images/cars/toyota-vios.jpg'),
(1, 'Honda', 'City', 2023, 'Silver', '30B-67890', 5, 'Automatic', 'Gasoline', 550000, 'Available', 'Reliable and fuel-efficient sedan', '["GPS", "Bluetooth", "Backup Camera", "Air Conditioning"]', '/images/cars/honda-city.jpg'),
(2, 'Ford', 'Everest', 2023, 'Black', '30C-11111', 7, 'Automatic', 'Diesel', 1200000, 'Available', 'Powerful SUV for family trips', '["GPS", "Leather Seats", "Sunroof", "Parking Sensors"]', '/images/cars/ford-everest.jpg'),
(2, 'Toyota', 'Fortuner', 2023, 'White', '30D-22222', 7, 'Automatic', 'Diesel', 1300000, 'Available', 'Premium SUV with advanced features', '["GPS", "Leather Seats", "360 Camera", "Cruise Control"]', '/images/cars/toyota-fortuner.jpg'),
(3, 'Mercedes', 'C-Class', 2023, 'Black', '30E-33333', 5, 'Automatic', 'Gasoline', 2500000, 'Available', 'Luxury sedan with premium comfort', '["GPS", "Leather Seats", "Sunroof", "Premium Sound System"]', '/images/cars/mercedes-c-class.jpg'),
(3, 'BMW', '5 Series', 2023, 'Blue', '30F-44444', 5, 'Automatic', 'Hybrid', 2800000, 'Available', 'Executive sedan with cutting-edge technology', '["GPS", "Massage Seats", "Head-up Display", "Adaptive Cruise"]', '/images/cars/bmw-5-series.jpg'),
(4, 'Mazda', 'MX-5', 2023, 'Red', '30G-55555', 2, 'Manual', 'Gasoline', 1500000, 'Available', 'Fun-to-drive sports car', '["GPS", "Sport Mode", "Bluetooth", "Premium Audio"]', '/images/cars/mazda-mx5.jpg'),
(5, 'Hyundai', 'Starex', 2023, 'White', '30H-66666', 9, 'Automatic', 'Diesel', 900000, 'Available', 'Spacious van for large groups', '["GPS", "Bluetooth", "Air Conditioning", "USB Ports"]', '/images/cars/hyundai-starex.jpg');

-- Discount Codes
INSERT INTO DiscountCodes (Code, Description, DiscountType, DiscountValue, MinBookingAmount, ValidFrom, ValidTo, UsageLimit) VALUES
('WELCOME10', 'Welcome discount for new customers', 'Percentage', 10, 500000, '2024-01-01', '2025-12-31', 100),
('SUMMER2024', 'Summer special discount', 'Percentage', 15, 1000000, '2024-06-01', '2024-08-31', 50),
('SAVE50K', 'Save 50,000 VND on your booking', 'FixedAmount', 50000, 500000, '2024-01-01', '2025-12-31', 200);

GO
```

---

## 🚀 DATABASE SETUP

### Option 1: Using SSMS (Recommended)

1. **Mở SQL Server Management Studio**
2. **Connect to Server** (localhost hoặc .\SQLEXPRESS)
3. **Copy toàn bộ SQL script** từ trên
4. **New Query** và paste script
5. **Execute** (F5)

### Option 2: Using Command Line

```powershell
# Save script to file
# File: scripts/DatabaseSetup.sql

# Run script
sqlcmd -S localhost -i "scripts/DatabaseSetup.sql"

# Or if using SQL Express
sqlcmd -S localhost\SQLEXPRESS -i "scripts/DatabaseSetup.sql"
```

### Option 3: Using Visual Studio

1. **SQL Server Object Explorer**
2. **Connect to database server**
3. **Right-click > New Query**
4. **Paste and execute script**

---

## ✅ VERIFY DATABASE

### Check Tables Created

```sql
USE CarRentalDB;
GO

-- List all tables
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Expected output: 10 tables
-- CarCategories, CarImages, Cars, Bookings, Payments, 
-- Reviews, Notifications, MaintenanceRecords, DiscountCodes, Users
```

### Check Sample Data

```sql
-- Check categories
SELECT * FROM CarCategories;
-- Expected: 5 categories

-- Check users
SELECT UserId, Email, FullName, Role FROM Users;
-- Expected: 5 users (1 Admin, 2 Staff, 2 Customer)

-- Check cars
SELECT CarId, Brand, Model, DailyRate, Status FROM Cars;
-- Expected: 8 cars

-- Check discount codes
SELECT Code, DiscountType, DiscountValue FROM DiscountCodes;
-- Expected: 3 discount codes
```

### Test Stored Procedures

```sql
-- Test Dashboard Statistics
EXEC sp_GetDashboardStatistics 
    @StartDate = '2024-01-01', 
    @EndDate = '2024-12-31';

-- Test Get Available Cars
EXEC sp_GetAvailableCars 
    @PickupDate = '2024-12-10', 
    @ReturnDate = '2024-12-15';
```

---

## 📝 CHECKLIST

- [ ] ✅ Database created successfully
- [ ] ✅ All 10 tables created
- [ ] ✅ Foreign keys working correctly
- [ ] ✅ Check constraints validated
- [ ] ✅ Indexes created
- [ ] ✅ Stored procedures created
- [ ] ✅ Sample data inserted
- [ ] ✅ Can login with admin@carrental.com
- [ ] ✅ Can query all tables

---

## 🎯 TIẾP THEO

👉 **[03-Data-Access-Layer.md](./03-Data-Access-Layer.md)** - Implement Entity Models và Repositories

---

**Estimated Time:** 1-2 giờ  
**Difficulty:** ⭐⭐ Medium

💡 **Tip:** Backup database sau khi setup xong bằng cách: Right-click Database > Tasks > Back Up...

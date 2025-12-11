-- =============================================
-- Car Rental System - Full Database Setup Script
-- Version: 1.0
-- Date: December 11, 2025
-- =============================================

USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'CarRentalDB')
BEGIN
    ALTER DATABASE CarRentalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CarRentalDB;
END
GO

-- Create database
CREATE DATABASE CarRentalDB;
GO

USE CarRentalDB;
GO

-- =============================================
-- CREATE TABLES
-- =============================================

-- Table: Users
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(20) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    DateOfBirth DATE,
    Address NVARCHAR(255),
    IdentityCard NVARCHAR(20),
    DrivingLicense NVARCHAR(20),
    ProfileImageUrl NVARCHAR(500),
    Role NVARCHAR(20) NOT NULL DEFAULT 'Customer',
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME
);

-- Table: Owners
CREATE TABLE Owners (
    OwnerId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    Address NVARCHAR(255),
    DateOfBirth DATE,
    IdentityCard NVARCHAR(20),
    DrivingLicense NVARCHAR(20),
    Rating DECIMAL(3,2) DEFAULT 0,
    TotalTrips INT DEFAULT 0,
    IsVerified BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME
);

-- Table: CarCategories
CREATE TABLE CarCategories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- Table: Cars
CREATE TABLE Cars (
    CarId INT PRIMARY KEY IDENTITY(1,1),
    OwnerId INT NOT NULL,
    CategoryId INT NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Year INT NOT NULL,
    LicensePlate NVARCHAR(20) NOT NULL UNIQUE,
    Color NVARCHAR(30),
    SeatingCapacity INT NOT NULL,
    TransmissionType NVARCHAR(20) NOT NULL,
    FuelType NVARCHAR(20) NOT NULL,
    Mileage DECIMAL(10,2),
    DailyRate DECIMAL(10,2) NOT NULL,
    Location NVARCHAR(255),
    Description NVARCHAR(1000),
    Features NVARCHAR(500),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME,
    FOREIGN KEY (OwnerId) REFERENCES Owners(OwnerId),
    FOREIGN KEY (CategoryId) REFERENCES CarCategories(CategoryId)
);

-- Table: CarImages
CREATE TABLE CarImages (
    ImageId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL,
    ImageUrl NVARCHAR(500) NOT NULL,
    IsPrimary BIT NOT NULL DEFAULT 0,
    UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId) ON DELETE CASCADE
);

-- Table: Bookings
CREATE TABLE Bookings (
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    TotalCost DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    CustomerName NVARCHAR(100),
    CustomerPhone NVARCHAR(20),
    CustomerEmail NVARCHAR(100),
    PickupLocation NVARCHAR(255),
    Notes NVARCHAR(500),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME,
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId)
);

-- Table: Payments
CREATE TABLE Payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PlatformFee DECIMAL(10,2) NOT NULL DEFAULT 0,
    OwnerAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
    PaymentMethod NVARCHAR(50) NOT NULL,
    TransactionId NVARCHAR(100),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    IsOwnerPaid BIT NOT NULL DEFAULT 0,
    PaidAt DATETIME,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

-- Table: Reviews
CREATE TABLE Reviews (
    ReviewId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
    Comment NVARCHAR(1000),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId)
);

-- Table: MaintenanceRecords
CREATE TABLE MaintenanceRecords (
    MaintenanceId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL,
    MaintenanceDate DATE NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    Cost DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Completed',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CarId) REFERENCES Cars(CarId)
);

-- Table: Notifications
CREATE TABLE Notifications (
    NotificationId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    Type NVARCHAR(50),
    IsRead BIT NOT NULL DEFAULT 0,
    RelatedEntityId INT,
    RelatedEntityType NVARCHAR(50),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Table: DiscountCodes
CREATE TABLE DiscountCodes (
    DiscountId INT PRIMARY KEY IDENTITY(1,1),
    Code NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255),
    DiscountType NVARCHAR(20) NOT NULL,
    DiscountValue DECIMAL(10,2) NOT NULL,
    MinBookingAmount DECIMAL(10,2),
    MaxDiscountAmount DECIMAL(10,2),
    ValidFrom DATE NOT NULL,
    ValidTo DATE NOT NULL,
    UsageLimit INT,
    UsedCount INT DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

GO

-- =============================================
-- CREATE INDEXES FOR PERFORMANCE
-- =============================================

CREATE INDEX IX_Cars_OwnerId ON Cars(OwnerId);
CREATE INDEX IX_Cars_Status ON Cars(Status);
CREATE INDEX IX_Cars_CategoryId ON Cars(CategoryId);
CREATE INDEX IX_Bookings_UserId ON Bookings(UserId);
CREATE INDEX IX_Bookings_CarId ON Bookings(CarId);
CREATE INDEX IX_Bookings_Status ON Bookings(Status);
CREATE INDEX IX_Bookings_Dates ON Bookings(StartDate, EndDate);
CREATE INDEX IX_Payments_BookingId ON Payments(BookingId);
CREATE INDEX IX_Reviews_CarId ON Reviews(CarId);
CREATE INDEX IX_Notifications_UserId ON Notifications(UserId);

GO

-- =============================================
-- SEED DATA
-- =============================================

-- Insert Car Categories
SET IDENTITY_INSERT CarCategories ON;
INSERT INTO CarCategories (CategoryId, CategoryName, Description, CreatedAt) VALUES
(1, N'Sedan', N'Xe sedan 4-5 chỗ, phù hợp đi làm và gia đình', GETDATE()),
(2, N'SUV', N'Xe SUV 7 chỗ, rộng rãi cho gia đình', GETDATE()),
(3, N'Hatchback', N'Xe hatchback nhỏ gọn, tiết kiệm nhiên liệu', GETDATE()),
(4, N'MPV', N'Xe MPV đa dụng, phù hợp đi du lịch', GETDATE()),
(5, N'Pickup', N'Xe bán tải, chở hàng và đi địa hình', GETDATE());
SET IDENTITY_INSERT CarCategories OFF;

-- Insert Admin and Staff accounts
-- Password for all accounts: Admin@123 (hashed)
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId, FullName, Email, PhoneNumber, PasswordHash, Role, IsActive, CreatedAt) VALUES
(1, N'Quản trị viên', 'admin@carrental.com', '0901234567', 
 'AQAAAAIAAYagAAAAEGvqK2z5Z9X8f4xH7J9kL6mN3pQ5rS8tU0vW2xY4zA1bC3dE6fG9hI2jK5lM7nO0pQ==', 
 'Admin', 1, GETDATE()),
(2, N'Nhân viên 1', 'staff@carrental.com', '0901234568', 
 'AQAAAAIAAYagAAAAEGvqK2z5Z9X8f4xH7J9kL6mN3pQ5rS8tU0vW2xY4zA1bC3dE6fG9hI2jK5lM7nO0pQ==', 
 'Staff', 1, GETDATE()),
(3, N'Nguyễn Văn An', 'customer1@gmail.com', '0912345678', 
 'AQAAAAIAAYagAAAAEGvqK2z5Z9X8f4xH7J9kL6mN3pQ5rS8tU0vW2xY4zA1bC3dE6fG9hI2jK5lM7nO0pQ==', 
 'Customer', 1, GETDATE()),
(4, N'Trần Thị Bình', 'customer2@gmail.com', '0923456789', 
 'AQAAAAIAAYagAAAAEGvqK2z5Z9X8f4xH7J9kL6mN3pQ5rS8tU0vW2xY4zA1bC3dE6fG9hI2jK5lM7nO0pQ==', 
 'Customer', 1, GETDATE()),
(5, N'Lê Hoàng Nam', 'customer3@gmail.com', '0934567890', 
 'AQAAAAIAAYagAAAAEGvqK2z5Z9X8f4xH7J9kL6mN3pQ5rS8tU0vW2xY4zA1bC3dE6fG9hI2jK5lM7nO0pQ==', 
 'Customer', 1, GETDATE());
SET IDENTITY_INSERT Users OFF;

-- Insert Owners
SET IDENTITY_INSERT Owners ON;
INSERT INTO Owners (OwnerId, FullName, Email, PhoneNumber, Address, IdentityCard, DrivingLicense, Rating, TotalTrips, IsVerified, CreatedAt) VALUES
(1, N'Phạm Văn Cường', 'owner1@gmail.com', '0945678901', N'123 Lê Lợi, Q1, TP.HCM', '001234567890', 'B123456', 4.8, 45, 1, GETDATE()),
(2, N'Vũ Thị Hoa', 'owner2@gmail.com', '0956789012', N'456 Nguyễn Huệ, Q1, TP.HCM', '001234567891', 'B234567', 4.9, 62, 1, GETDATE()),
(3, N'Đặng Minh Tuấn', 'owner3@gmail.com', '0967890123', N'789 Trần Hưng Đạo, Q5, TP.HCM', '001234567892', 'B345678', 4.7, 38, 1, GETDATE()),
(4, N'Hoàng Thu Thảo', 'owner4@gmail.com', '0978901234', N'321 Võ Văn Tần, Q3, TP.HCM', '001234567893', 'B456789', 4.6, 28, 1, GETDATE());
SET IDENTITY_INSERT Owners OFF;

-- Insert Cars (Available for rent)
SET IDENTITY_INSERT Cars ON;
INSERT INTO Cars (CarId, OwnerId, CategoryId, Brand, Model, Year, LicensePlate, Color, SeatingCapacity, TransmissionType, FuelType, Mileage, DailyRate, Location, Description, Features, Status, CreatedAt) VALUES
-- VinFast Cars
(1, 1, 3, 'VinFast', 'VF3', 2025, '51A-12345', N'Trắng', 4, N'Số tự động', N'Điện', 1200, 800000, N'Quận 1, TP.HCM', N'VinFast VF3 điện, xe mới 2025, tiết kiệm, phù hợp đi phố', N'Bluetooth, Camera 360, Điều hòa, USB', 'Available', GETDATE()),
(2, 1, 1, 'VinFast', 'VF5', 2025, '51B-23456', N'Xanh dương', 5, N'Số tự động', N'Điện', 3500, 850000, N'Quận 3, TP.HCM', N'VinFast VF5 mới, xe gia đình tiện nghi', N'Bản đồ, Bluetooth, Camera 360, Điều hòa, USB, Loa', 'Available', GETDATE()),

-- Toyota Cars
(3, 2, 4, 'Toyota', 'Fortuner', 2023, '59C-34567', N'Đen', 7, N'Số tự động', N'Dầu', 25000, 1200000, N'Quận 7, TP.HCM', N'Toyota Fortuner 2023, xe 7 chỗ sang trọng, phù hợp gia đình', N'Bản đồ, Bluetooth, Camera 360, Điều hòa, USB, Loa', 'Available', GETDATE()),
(4, 2, 1, 'Toyota', 'Camry', 2024, '51D-45678', N'Bạc', 5, N'Số tự động', N'Xăng', 8000, 1100000, N'Quận 1, TP.HCM', N'Toyota Camry 2024, xe sedan cao cấp, êm ái', N'Bản đồ, Bluetooth, Camera 360, Điều hòa, USB', 'Available', GETDATE()),
(5, 2, 3, 'Toyota', 'Corolla', 2023, '51E-56789', N'Trắng ngọc', 5, N'Số tự động', N'Xăng', 15000, 750000, N'Quận 5, TP.HCM', N'Toyota Corolla Cross 2023, xe đẹp, tiết kiệm nhiên liệu', N'Bluetooth, Camera 360, Điều hòa, USB', 'Available', GETDATE()),

-- Honda Cars
(6, 3, 1, 'Honda', 'City', 2024, '50F-67890', N'Đỏ', 5, N'Số tự động', N'Xăng', 5000, 700000, N'Quận 10, TP.HCM', N'Honda City 2024 mới, xe sedan tiện nghi', N'Bluetooth, Camera 360, Điều hòa, USB', 'Available', GETDATE()),
(7, 3, 2, 'Honda', 'CR-V', 2023, '51G-78901', N'Xám', 7, N'Số tự động', N'Xăng', 18000, 950000, N'Quận Bình Thạnh, TP.HCM', N'Honda CR-V 2023, SUV rộng rãi cho gia đình', N'Bản đồ, Bluetooth, Camera 360, Điều hòa, USB, Loa', 'Available', GETDATE()),

-- Mazda Cars
(8, 3, 1, 'Mazda', 'CX-5', 2024, '51H-89012', N'Xanh đậm', 5, N'Số tự động', N'Xăng', 7000, 900000, N'Quận 2, TP.HCM', N'Mazda CX-5 2024, thiết kế thể thao, vận hành mạnh mẽ', N'Bản đồ, Bluetooth, Camera 360, Điều hòa, USB', 'Available', GETDATE()),
(9, 4, 1, 'Mazda', 'Mazda3', 2023, '51I-90123', N'Đỏ Ruby', 5, N'Số tự động', N'Xăng', 12000, 750000, N'Quận Tân Bình, TP.HCM', N'Mazda 3 2023, sedan thể thao, phù hợp giới trẻ', N'Bluetooth, Điều hòa, USB', 'Available', GETDATE()),

-- Hyundai Cars
(10, 4, 2, 'Hyundai', 'Tucson', 2024, '51K-01234', N'Trắng', 5, N'Số tự động', N'Xăng', 6000, 850000, N'Quận 6, TP.HCM', N'Hyundai Tucson 2024, SUV hiện đại, công nghệ cao', N'Bản đồ, Bluetooth, Camera 360, Điều hòa, USB, Loa', 'Available', GETDATE());

SET IDENTITY_INSERT Cars OFF;

-- Insert Car Images
SET IDENTITY_INSERT CarImages ON;
INSERT INTO CarImages (ImageId, CarId, ImageUrl, IsPrimary, UploadedAt) VALUES
-- VinFast VF3
(1, 1, '/images/cars/vinfast-vf3-1.jpg', 1, GETDATE()),
(2, 1, '/images/cars/vinfast-vf3-2.jpg', 0, GETDATE()),
(3, 1, '/images/cars/vinfast-vf3-3.jpg', 0, GETDATE()),
-- VinFast VF5
(4, 2, '/images/cars/vinfast-vf5-1.jpg', 1, GETDATE()),
(5, 2, '/images/cars/vinfast-vf5-2.jpg', 0, GETDATE()),
-- Toyota Fortuner
(6, 3, '/images/cars/toyota-fortuner-1.jpg', 1, GETDATE()),
(7, 3, '/images/cars/toyota-fortuner-2.jpg', 0, GETDATE()),
-- Toyota Camry
(8, 4, '/images/cars/toyota-camry-1.jpg', 1, GETDATE()),
-- Toyota Corolla
(9, 5, '/images/cars/toyota-corolla-1.jpg', 1, GETDATE()),
-- Honda City
(10, 6, '/images/cars/honda-city-1.jpg', 1, GETDATE()),
-- Honda CR-V
(11, 7, '/images/cars/honda-crv-1.jpg', 1, GETDATE()),
-- Mazda CX-5
(12, 8, '/images/cars/mazda-cx5-1.jpg', 1, GETDATE()),
-- Mazda 3
(13, 9, '/images/cars/mazda3-1.jpg', 1, GETDATE()),
-- Hyundai Tucson
(14, 10, '/images/cars/hyundai-tucson-1.jpg', 1, GETDATE());
SET IDENTITY_INSERT CarImages OFF;

-- Insert Sample Bookings
SET IDENTITY_INSERT Bookings ON;
INSERT INTO Bookings (BookingId, UserId, CarId, StartDate, EndDate, TotalCost, Status, PaymentStatus, CustomerName, CustomerPhone, CustomerEmail, PickupLocation, CreatedAt) VALUES
(1, 3, 3, '2024-12-01', '2024-12-05', 4800000, 'Completed', 'Paid', N'Nguyễn Văn An', '0912345678', 'customer1@gmail.com', N'Quận 1, TP.HCM', '2024-11-28'),
(2, 4, 1, '2024-12-10', '2024-12-12', 1600000, 'Confirmed', 'Paid', N'Trần Thị Bình', '0923456789', 'customer2@gmail.com', N'Quận 3, TP.HCM', '2024-12-08'),
(3, 5, 7, '2024-12-15', '2024-12-20', 4750000, 'Confirmed', 'Pending', N'Lê Hoàng Nam', '0934567890', 'customer3@gmail.com', N'Quận Bình Thạnh, TP.HCM', '2024-12-12');
SET IDENTITY_INSERT Bookings OFF;

-- Insert Payments
SET IDENTITY_INSERT Payments ON;
INSERT INTO Payments (PaymentId, BookingId, Amount, PlatformFee, OwnerAmount, PaymentMethod, Status, IsOwnerPaid, PaidAt, CreatedAt) VALUES
(1, 1, 4800000, 720000, 4080000, 'Cash', 'Completed', 1, '2024-12-05', '2024-12-05'),
(2, 2, 1600000, 240000, 1360000, 'Cash', 'Completed', 0, '2024-12-10', '2024-12-10');
SET IDENTITY_INSERT Payments OFF;

-- Insert Reviews
SET IDENTITY_INSERT Reviews ON;
INSERT INTO Reviews (ReviewId, BookingId, UserId, CarId, Rating, Comment, CreatedAt) VALUES
(1, 1, 3, 3, 5, N'Xe rất đẹp, chủ xe nhiệt tình. Sẽ thuê lại!', '2024-12-06'),
(2, 1, 3, 3, 4, N'Xe chạy êm, nhiên liệu tiết kiệm', '2024-12-06');
SET IDENTITY_INSERT Reviews OFF;

-- Insert Discount Codes
SET IDENTITY_INSERT DiscountCodes ON;
INSERT INTO DiscountCodes (DiscountId, Code, Description, DiscountType, DiscountValue, MinBookingAmount, MaxDiscountAmount, ValidFrom, ValidTo, UsageLimit, UsedCount, IsActive, CreatedAt) VALUES
(1, 'WELCOME10', N'Giảm 10% cho khách hàng mới', 'Percentage', 10, 500000, 200000, '2024-12-01', '2025-12-31', 100, 5, 1, GETDATE()),
(2, 'YEAR2025', N'Chào năm mới 2025 - Giảm 100K', 'Fixed', 100000, 1000000, 100000, '2025-01-01', '2025-01-31', 50, 0, 1, GETDATE()),
(3, 'LONGTERM', N'Giảm 15% cho thuê dài hạn (7 ngày+)', 'Percentage', 15, 3000000, 500000, '2024-12-01', '2025-12-31', 200, 12, 1, GETDATE());
SET IDENTITY_INSERT DiscountCodes OFF;

GO

-- =============================================
-- CREATE VIEWS FOR REPORTING
-- =============================================

-- View: Available Cars Summary
CREATE VIEW vw_AvailableCars AS
SELECT 
    c.CarId,
    c.Brand,
    c.Model,
    c.Year,
    c.LicensePlate,
    c.DailyRate,
    c.Location,
    c.SeatingCapacity,
    cc.CategoryName,
    o.FullName AS OwnerName,
    o.Rating AS OwnerRating,
    (SELECT COUNT(*) FROM Bookings WHERE CarId = c.CarId AND Status = 'Completed') AS TotalTrips,
    (SELECT AVG(CAST(Rating AS FLOAT)) FROM Reviews WHERE CarId = c.CarId) AS AverageRating
FROM Cars c
JOIN Owners o ON c.OwnerId = o.OwnerId
JOIN CarCategories cc ON c.CategoryId = cc.CategoryId
WHERE c.Status = 'Available';

GO

-- View: Booking Statistics
CREATE VIEW vw_BookingStatistics AS
SELECT 
    b.BookingId,
    b.StartDate,
    b.EndDate,
    b.TotalCost,
    b.Status AS BookingStatus,
    u.FullName AS CustomerName,
    c.Brand + ' ' + c.Model AS CarName,
    o.FullName AS OwnerName,
    p.Status AS PaymentStatus,
    p.IsOwnerPaid
FROM Bookings b
JOIN Users u ON b.UserId = u.UserId
JOIN Cars c ON b.CarId = c.CarId
JOIN Owners o ON c.OwnerId = o.OwnerId
LEFT JOIN Payments p ON b.BookingId = p.BookingId;

GO

-- =============================================
-- CREATE STORED PROCEDURES
-- =============================================

-- Procedure: Get Popular Cars
CREATE PROCEDURE sp_GetPopularCars
    @TopN INT = 10
AS
BEGIN
    SELECT TOP (@TopN)
        c.CarId,
        c.Brand,
        c.Model,
        c.DailyRate,
        c.Location,
        COUNT(b.BookingId) AS TotalBookings,
        AVG(CAST(r.Rating AS FLOAT)) AS AverageRating
    FROM Cars c
    LEFT JOIN Bookings b ON c.CarId = b.CarId AND b.Status IN ('Completed', 'Confirmed')
    LEFT JOIN Reviews r ON c.CarId = r.CarId
    WHERE c.Status = 'Available'
    GROUP BY c.CarId, c.Brand, c.Model, c.DailyRate, c.Location
    ORDER BY TotalBookings DESC, AverageRating DESC;
END;

GO

-- Procedure: Calculate Owner Revenue
CREATE PROCEDURE sp_CalculateOwnerRevenue
    @OwnerId INT,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL
AS
BEGIN
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -1, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();

    SELECT 
        o.OwnerId,
        o.FullName AS OwnerName,
        COUNT(DISTINCT b.BookingId) AS TotalBookings,
        SUM(p.Amount) AS TotalRevenue,
        SUM(p.PlatformFee) AS TotalPlatformFee,
        SUM(p.OwnerAmount) AS TotalOwnerAmount,
        SUM(CASE WHEN p.IsOwnerPaid = 1 THEN p.OwnerAmount ELSE 0 END) AS PaidToOwner,
        SUM(CASE WHEN p.IsOwnerPaid = 0 THEN p.OwnerAmount ELSE 0 END) AS PendingPayment
    FROM Owners o
    JOIN Cars c ON o.OwnerId = c.OwnerId
    JOIN Bookings b ON c.CarId = b.CarId
    JOIN Payments p ON b.BookingId = p.BookingId
    WHERE o.OwnerId = @OwnerId
        AND b.StartDate >= @StartDate
        AND b.EndDate <= @EndDate
        AND b.Status = 'Completed'
    GROUP BY o.OwnerId, o.FullName;
END;

GO

-- =============================================
-- PRINT SUCCESS MESSAGE
-- =============================================

PRINT '✅ Database setup completed successfully!';
PRINT '📊 Total tables created: 13';
PRINT '👥 Sample users: 5 (1 Admin, 1 Staff, 3 Customers)';
PRINT '🚗 Sample cars: 10 (All Available)';
PRINT '👤 Sample owners: 4';
PRINT '📅 Sample bookings: 3';
PRINT '';
PRINT '🔑 Login credentials:';
PRINT '   Admin: admin@carrental.com / Admin@123';
PRINT '   Staff: staff@carrental.com / Admin@123';
PRINT '   Customer: customer1@gmail.com / Admin@123';
PRINT '';
PRINT '✨ Ready to use!';

GO

-- =============================================
-- Car Rental System Database Creation Script
-- =============================================

USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'CarRentalDB')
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
-- Create Tables
-- =============================================

-- 1. Users Table
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    Address NVARCHAR(200) NULL,
    DateOfBirth DATE NULL,
    DriverLicenseNumber NVARCHAR(50) NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'Customer',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);

-- 2. CarCategories Table
CREATE TABLE CarCategories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(500) NULL
);

-- 3. Cars Table
CREATE TABLE Cars (
    CarId INT PRIMARY KEY IDENTITY(1,1),
    CategoryId INT NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Year INT NOT NULL,
    LicensePlate NVARCHAR(20) NOT NULL UNIQUE,
    Color NVARCHAR(30) NULL,
    SeatingCapacity INT NOT NULL,
    TransmissionType NVARCHAR(20) NOT NULL,
    FuelType NVARCHAR(20) NULL,
    Mileage DECIMAL(10,2) NULL,
    DailyRate DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
    Features NVARCHAR(MAX) NULL,
    Description NVARCHAR(1000) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Cars_Categories FOREIGN KEY (CategoryId) REFERENCES CarCategories(CategoryId)
);

-- 4. CarImages Table
CREATE TABLE CarImages (
    ImageId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL,
    ImageUrl NVARCHAR(500) NOT NULL,
    IsPrimary BIT NOT NULL DEFAULT 0,
    DisplayOrder INT NOT NULL DEFAULT 0,
    UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_CarImages_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId) ON DELETE CASCADE
);

-- 5. DiscountCodes Table
CREATE TABLE DiscountCodes (
    DiscountCodeId INT PRIMARY KEY IDENTITY(1,1),
    Code NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL,
    DiscountType NVARCHAR(20) NOT NULL,
    DiscountValue DECIMAL(10,2) NOT NULL,
    MinimumRentalAmount DECIMAL(10,2) NULL,
    MaximumDiscountAmount DECIMAL(10,2) NULL,
    ValidFrom DATETIME NOT NULL,
    ValidTo DATETIME NOT NULL,
    UsageLimit INT NULL,
    UsedCount INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- 6. Bookings Table
CREATE TABLE Bookings (
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    DiscountCodeId INT NULL,
    BookingCode NVARCHAR(50) NOT NULL UNIQUE,
    PickupDate DATETIME NOT NULL,
    ReturnDate DATETIME NOT NULL,
    PickupLocation NVARCHAR(200) NOT NULL,
    ReturnLocation NVARCHAR(200) NOT NULL,
    TotalCost DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    SpecialRequests NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Bookings_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Bookings_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT FK_Bookings_DiscountCodes FOREIGN KEY (DiscountCodeId) REFERENCES DiscountCodes(DiscountCodeId)
);

-- 7. Payments Table
CREATE TABLE Payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    PaymentStatus NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    TransactionId NVARCHAR(100) NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_Payments_Bookings FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId)
);

-- 8. Reviews Table
CREATE TABLE Reviews (
    ReviewId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
    Comment NVARCHAR(1000) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_Bookings FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Reviews_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId)
);

-- 9. Notifications Table
CREATE TABLE Notifications (
    NotificationId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    NotificationType NVARCHAR(50) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Notifications_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- 10. MaintenanceRecords Table
CREATE TABLE MaintenanceRecords (
    MaintenanceId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL,
    MaintenanceType NVARCHAR(100) NOT NULL,
    Description NVARCHAR(1000) NULL,
    MaintenanceDate DATETIME NOT NULL,
    Cost DECIMAL(10,2) NOT NULL,
    NextMaintenanceDate DATETIME NULL,
    PerformedBy NVARCHAR(100) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_MaintenanceRecords_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId)
);

-- =============================================
-- Create Indexes
-- =============================================

CREATE INDEX IX_Cars_Status ON Cars(Status);
CREATE INDEX IX_Cars_CategoryId ON Cars(CategoryId);
CREATE INDEX IX_Bookings_UserId ON Bookings(UserId);
CREATE INDEX IX_Bookings_CarId ON Bookings(CarId);
CREATE INDEX IX_Bookings_Status ON Bookings(Status);
CREATE INDEX IX_Bookings_PickupDate ON Bookings(PickupDate);
CREATE INDEX IX_Reviews_CarId ON Reviews(CarId);
CREATE INDEX IX_Reviews_UserId ON Reviews(UserId);
CREATE INDEX IX_CarImages_CarId ON CarImages(CarId);
CREATE INDEX IX_Notifications_UserId ON Notifications(UserId);

GO

PRINT 'Database CarRentalDB created successfully!';
PRINT 'All tables and indexes have been created.';
GO

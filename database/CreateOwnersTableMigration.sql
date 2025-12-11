-- =============================================
-- Migration: Create Owners Table and Update Cars
-- Date: 2025-12-10
-- =============================================

USE CarRentalDB;
GO

-- 1. Create Owners Table
CREATE TABLE Owners (
    OwnerId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(20) NOT NULL,
    Address NVARCHAR(200) NULL,
    DateOfBirth DATE NULL,
    IdentityNumber NVARCHAR(50) NULL,
    AverageRating DECIMAL(3,2) NULL DEFAULT 5.0,
    TotalTrips INT NOT NULL DEFAULT 0,
    IsVerified BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO

-- 2. Drop existing Foreign Key constraint if exists
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Cars_Users_OwnerId')
BEGIN
    ALTER TABLE Cars DROP CONSTRAINT FK_Cars_Users_OwnerId;
END
GO

-- 3. Set existing OwnerId to NULL temporarily
UPDATE Cars SET OwnerId = NULL WHERE OwnerId IS NOT NULL;
GO

-- 4. Insert sample owners
SET IDENTITY_INSERT Owners ON;

INSERT INTO Owners (OwnerId, FullName, Email, PhoneNumber, Address, DateOfBirth, IdentityNumber, AverageRating, TotalTrips, IsVerified, CreatedAt) VALUES
(1, N'Dương Minh Nhựt', 'duongminhnhut@gmail.com', '0901234567', N'Phường 02, Quận Tân Bình, TP. Hồ Chí Minh', '1985-03-15', '079085001234', 5.0, 61, 1, GETDATE()),
(2, N'Nguyễn Thị Hương', 'nguyenthihuong@gmail.com', '0912345678', N'Phường Bến Nghé, Quận 1, TP. Hồ Chí Minh', '1990-07-20', '079090002345', 4.8, 45, 1, GETDATE()),
(3, N'Trần Văn Nam', 'tranvannam@gmail.com', '0923456789', N'Phường Tân Sơn Nhì, Quận Tân Bình, TP. Hồ Chí Minh', '1988-11-10', '079088003456', 4.9, 52, 1, GETDATE()),
(4, N'Lê Thị Mai', 'lethimai@gmail.com', '0934567890', N'Phường Bến Thành, Quận 1, TP. Hồ Chí Minh', '1992-05-25', '079092004567', 4.7, 38, 1, GETDATE()),
(5, N'Phạm Minh Tuấn', 'phamminhtuan@gmail.com', '0945678901', N'Phường 12, Quận 10, TP. Hồ Chí Minh', '1987-09-08', '079087005678', 4.9, 41, 1, GETDATE()),
(6, N'Hoàng Thị Lan', 'hoangthilan@gmail.com', '0956789012', N'Phường Tân Định, Quận 1, TP. Hồ Chí Minh', '1991-12-18', '079091006789', 5.0, 55, 1, GETDATE()),
(7, N'Võ Văn Hùng', 'vovanhung@gmail.com', '0967890123', N'Phường Đa Kao, Quận 1, TP. Hồ Chí Minh', '1989-04-30', '079089007890', 4.8, 47, 1, GETDATE());

SET IDENTITY_INSERT Owners OFF;
GO

-- 5. Add new Foreign Key constraint pointing to Owners
ALTER TABLE Cars
ADD CONSTRAINT FK_Cars_Owners 
FOREIGN KEY (OwnerId) REFERENCES Owners(OwnerId) ON DELETE NO ACTION;
GO

-- 6. Update Cars with OwnerId (assign cars to owners)
UPDATE Cars SET OwnerId = 1 WHERE CarId BETWEEN 1 AND 10;   -- Dương Minh Nhựt owns 10 sedans
UPDATE Cars SET OwnerId = 2 WHERE CarId BETWEEN 11 AND 15;  -- Nguyễn Thị Hương owns 5 SUVs
UPDATE Cars SET OwnerId = 3 WHERE CarId BETWEEN 16 AND 22;  -- Trần Văn Nam owns 7 SUVs
UPDATE Cars SET OwnerId = 4 WHERE CarId BETWEEN 23 AND 28;  -- Lê Thị Mai owns 6 luxury cars
UPDATE Cars SET OwnerId = 5 WHERE CarId BETWEEN 29 AND 30;  -- Phạm Minh Tuấn owns 2 luxury cars
UPDATE Cars SET OwnerId = 6 WHERE CarId BETWEEN 31 AND 35;  -- Hoàng Thị Lan owns 5 sports cars
UPDATE Cars SET OwnerId = 7 WHERE CarId BETWEEN 36 AND 38;  -- Võ Văn Hùng owns 3 sports cars
GO

-- 6. Verify the migration
SELECT 
    c.CarId,
    c.Brand,
    c.Model,
    c.Location,
    c.OwnerId,
    o.FullName AS OwnerName,
    o.Email AS OwnerEmail,
    o.PhoneNumber AS OwnerPhone,
    o.AverageRating AS OwnerRating,
    o.TotalTrips AS OwnerTrips
FROM Cars c
LEFT JOIN Owners o ON c.OwnerId = o.OwnerId
ORDER BY c.CarId;
GO

PRINT 'Owners table created and Cars updated successfully!';
GO

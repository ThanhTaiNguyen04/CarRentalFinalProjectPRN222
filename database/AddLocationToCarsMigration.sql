-- =============================================
-- Migration: Add Location to Cars Table
-- Date: 2025-12-10
-- =============================================

USE CarRentalDB;
GO

-- 1. Add Location column to Cars table
ALTER TABLE Cars 
ADD Location NVARCHAR(200) NULL;
GO

-- 2. Update existing cars with location data
-- Assign locations based on owner/area
UPDATE Cars SET Location = N'Phường 02, Quận Tân Bình, TP. Hồ Chí Minh' WHERE CarId BETWEEN 1 AND 10;
UPDATE Cars SET Location = N'Phường Bến Nghé, Quận 1, TP. Hồ Chí Minh' WHERE CarId BETWEEN 11 AND 15;
UPDATE Cars SET Location = N'Phường Tân Sơn Nhì, Quận Tân Bình, TP. Hồ Chí Minh' WHERE CarId BETWEEN 16 AND 22;
UPDATE Cars SET Location = N'Phường Bến Thành, Quận 1, TP. Hồ Chí Minh' WHERE CarId BETWEEN 23 AND 28;
UPDATE Cars SET Location = N'Phường 12, Quận 10, TP. Hồ Chí Minh' WHERE CarId BETWEEN 29 AND 30;
UPDATE Cars SET Location = N'Phường Tân Định, Quận 1, TP. Hồ Chí Minh' WHERE CarId BETWEEN 31 AND 35;
UPDATE Cars SET Location = N'Phường Đa Kao, Quận 1, TP. Hồ Chí Minh' WHERE CarId BETWEEN 36 AND 38;
GO

-- 3. Verify the migration
SELECT 
    CarId,
    Brand,
    Model,
    Location,
    OwnerId
FROM Cars
ORDER BY CarId;
GO

PRINT 'Location migration completed successfully!';
GO

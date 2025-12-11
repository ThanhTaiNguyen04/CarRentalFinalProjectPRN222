-- =============================================
-- Migration: Add OwnerId to Cars Table
-- Date: 2025-12-10
-- =============================================

USE CarRentalDB;
GO

-- 1. Add OwnerId column to Cars table
ALTER TABLE Cars 
ADD OwnerId INT NULL;
GO

-- 2. Add Foreign Key constraint
ALTER TABLE Cars
ADD CONSTRAINT FK_Cars_Users_OwnerId 
FOREIGN KEY (OwnerId) REFERENCES Users(UserId) ON DELETE NO ACTION;
GO

-- 3. Update existing cars with owner data
-- Assign cars to existing customers (UserId 2-5)
UPDATE Cars SET OwnerId = 2 WHERE CarId BETWEEN 1 AND 10;   -- Customer 1 owns 10 sedans
UPDATE Cars SET OwnerId = 3 WHERE CarId BETWEEN 11 AND 22;  -- Customer 2 owns 12 SUVs
UPDATE Cars SET OwnerId = 4 WHERE CarId BETWEEN 23 AND 30;  -- Customer 3 owns 8 luxury cars
UPDATE Cars SET OwnerId = 5 WHERE CarId BETWEEN 31 AND 38;  -- Customer 4 owns 8 sports cars
GO

-- 4. Verify the migration
SELECT 
    c.CarId,
    c.Brand,
    c.Model,
    c.OwnerId,
    u.FullName AS OwnerName,
    u.Email AS OwnerEmail
FROM Cars c
LEFT JOIN Users u ON c.OwnerId = u.UserId
ORDER BY c.CarId;
GO

PRINT 'Migration completed successfully!';
GO

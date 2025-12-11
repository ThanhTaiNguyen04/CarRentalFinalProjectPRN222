-- Update Owner Entity class to match database
-- Run this after AddOwnerFieldsMigration.sql

USE CarRentalDB;
GO

-- Verify all Owner columns exist
SELECT 
    'Owners Table Columns' AS TableInfo,
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.Owners')
ORDER BY c.column_id;

-- Verify Cars table columns
SELECT 
    'Cars Table Columns' AS TableInfo,
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.Cars')
ORDER BY c.column_id;

-- Check for any pending owner registrations (if data exists)
IF EXISTS (SELECT * FROM dbo.Owners)
BEGIN
    SELECT COUNT(*) AS TotalOwners,
           SUM(CASE WHEN IsVerified = 1 THEN 1 ELSE 0 END) AS VerifiedOwners,
           SUM(CASE WHEN IsVerified = 0 THEN 1 ELSE 0 END) AS PendingOwners
    FROM dbo.Owners;
END

PRINT 'Verification completed!';
GO

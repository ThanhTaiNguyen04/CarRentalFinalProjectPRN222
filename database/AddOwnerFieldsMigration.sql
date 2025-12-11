-- Migration: Add Owner fields for identity documents and banking
-- Date: 2025-12-11

USE CarRentalDB;
GO

-- Add columns to Owners table if they don't exist
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IdentityCard')
BEGIN
    ALTER TABLE dbo.Owners ADD IdentityCard NVARCHAR(20) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IdentityCardFront')
BEGIN
    ALTER TABLE dbo.Owners ADD IdentityCardFront NVARCHAR(500) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IdentityCardBack')
BEGIN
    ALTER TABLE dbo.Owners ADD IdentityCardBack NVARCHAR(500) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'DrivingLicense')
BEGIN
    ALTER TABLE dbo.Owners ADD DrivingLicense NVARCHAR(20) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'DrivingLicenseImage')
BEGIN
    ALTER TABLE dbo.Owners ADD DrivingLicenseImage NVARCHAR(500) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'BankAccount')
BEGIN
    ALTER TABLE dbo.Owners ADD BankAccount NVARCHAR(50) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'BankName')
BEGIN
    ALTER TABLE dbo.Owners ADD BankName NVARCHAR(100) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'AccountHolderName')
BEGIN
    ALTER TABLE dbo.Owners ADD AccountHolderName NVARCHAR(100) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'Rating')
BEGIN
    ALTER TABLE dbo.Owners ADD Rating DECIMAL(3,2) DEFAULT 0 NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'TotalTrips')
BEGIN
    ALTER TABLE dbo.Owners ADD TotalTrips INT DEFAULT 0 NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IsVerified')
BEGIN
    ALTER TABLE dbo.Owners ADD IsVerified BIT DEFAULT 0 NOT NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'CreatedAt')
BEGIN
    ALTER TABLE dbo.Owners ADD CreatedAt DATETIME DEFAULT GETDATE() NOT NULL;
END

-- Add Description to Cars if missing (other fields already exist)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Cars') AND name = 'Description')
BEGIN
    ALTER TABLE dbo.Cars ADD Description NVARCHAR(1000) NULL;
END

PRINT 'Migration completed successfully!';
GO

-- Migration: Add Owner fields + Simple commission tracking (NO BANKING)
-- Date: 2025-12-11

USE CarRentalDB;
GO

-- ============================================
-- PART 1: OWNERS TABLE (Simple - No banking)
-- ============================================

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IdentityCard')
BEGIN
    ALTER TABLE dbo.Owners ADD IdentityCard NVARCHAR(20) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'DrivingLicense')
BEGIN
    ALTER TABLE dbo.Owners ADD DrivingLicense NVARCHAR(20) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'TotalTrips')
BEGIN
    ALTER TABLE dbo.Owners ADD TotalTrips INT DEFAULT 0 NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'Rating')
BEGIN
    ALTER TABLE dbo.Owners ADD Rating DECIMAL(3,2) DEFAULT 0 NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IsVerified')
BEGIN
    ALTER TABLE dbo.Owners ADD IsVerified BIT DEFAULT 0 NOT NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'CreatedAt')
BEGIN
    ALTER TABLE dbo.Owners ADD CreatedAt DATETIME DEFAULT GETDATE() NOT NULL;
END

-- Drop all banking and image columns (not needed)
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'BankAccount')
    ALTER TABLE dbo.Owners DROP COLUMN BankAccount;

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'BankName')
    ALTER TABLE dbo.Owners DROP COLUMN BankName;

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'AccountHolderName')
    ALTER TABLE dbo.Owners DROP COLUMN AccountHolderName;

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IdentityCardFront')
    ALTER TABLE dbo.Owners DROP COLUMN IdentityCardFront;

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'IdentityCardBack')
    ALTER TABLE dbo.Owners DROP COLUMN IdentityCardBack;

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Owners') AND name = 'DrivingLicenseImage')
    ALTER TABLE dbo.Owners DROP COLUMN DrivingLicenseImage;

-- ============================================
-- PART 2: PAYMENTS TABLE (Commission tracking)
-- ============================================

-- Commission rate (default 15%)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Payments') AND name = 'CommissionRate')
BEGIN
    ALTER TABLE dbo.Payments ADD CommissionRate DECIMAL(5,2) DEFAULT 15.0 NULL;
END

-- Commission amount (platform revenue)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Payments') AND name = 'CommissionAmount')
BEGIN
    ALTER TABLE dbo.Payments ADD CommissionAmount DECIMAL(18,2) DEFAULT 0 NULL;
END

-- Owner amount (amount to give to owner)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Payments') AND name = 'OwnerAmount')
BEGIN
    ALTER TABLE dbo.Payments ADD OwnerAmount DECIMAL(18,2) DEFAULT 0 NULL;
END

-- Flag: Admin already paid owner (outside system - cash/transfer)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Payments') AND name = 'IsOwnerPaid')
BEGIN
    ALTER TABLE dbo.Payments ADD IsOwnerPaid BIT DEFAULT 0 NOT NULL;
END

-- Date when admin marked as paid
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Payments') AND name = 'OwnerPaidAt')
BEGIN
    ALTER TABLE dbo.Payments ADD OwnerPaidAt DATETIME NULL;
END

-- Admin note (optional - how they paid: cash, bank, momo, etc.)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Payments') AND name = 'OwnerPaymentNote')
BEGIN
    ALTER TABLE dbo.Payments ADD OwnerPaymentNote NVARCHAR(500) NULL;
END
GO

-- Update existing payments to calculate commission (AFTER columns created)
UPDATE dbo.Payments
SET 
    CommissionRate = 15.0,
    CommissionAmount = Amount * 0.15,
    OwnerAmount = Amount * 0.85,
    IsOwnerPaid = 0
WHERE CommissionAmount IS NULL OR CommissionAmount = 0;
GO

-- ============================================
-- PART 3: CARS TABLE
-- ============================================

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Cars') AND name = 'Description')
BEGIN
    ALTER TABLE dbo.Cars ADD Description NVARCHAR(1000) NULL;
END

PRINT 'Migration completed successfully!';
PRINT 'Commission system enabled: Platform takes 15%, Owner gets 85%';
PRINT 'Admin can mark payments as paid (offline) via IsOwnerPaid flag';
GO

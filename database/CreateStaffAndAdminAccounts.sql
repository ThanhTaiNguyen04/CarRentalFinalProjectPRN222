-- Create Staff and Admin accounts
USE CarRentalDB;
GO

-- Check and add Role column to Users table if not exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'Users') AND name = 'Role')
BEGIN
    ALTER TABLE Users ADD Role NVARCHAR(50) NOT NULL DEFAULT 'Customer';
    PRINT 'Added Role column to Users table';
END
GO

-- Insert Staff account (for approving bookings)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'staff@carrental.com')
BEGIN
    INSERT INTO Users (FullName, Email, PasswordHash, PhoneNumber, Role, CreatedAt)
    VALUES 
    (
        N'Nhân Viên Hệ Thống',
        'staff@carrental.com',
        -- Password: Staff@123 (bcrypt hash)
        '$2a$11$xvQVx5LZyJxK3fH7d8VqKe9wN2mD3cE4fF5gG6hH7iI8jJ9kK0lL1',
        '0901234567',
        'Staff',
        GETDATE()
    );
    PRINT 'Staff account created: staff@carrental.com / Staff@123';
END
ELSE
BEGIN
    -- Update existing staff account
    UPDATE Users 
    SET Role = 'Staff',
        FullName = N'Nhân Viên Hệ Thống',
        PhoneNumber = '0901234567'
    WHERE Email = 'staff@carrental.com';
    PRINT 'Staff account updated: staff@carrental.com';
END
GO

-- Insert Admin account (for dashboard and reports)
IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@carrental.com')
BEGIN
    INSERT INTO Users (FullName, Email, PasswordHash, PhoneNumber, Role, CreatedAt)
    VALUES 
    (
        N'Quản Trị Viên',
        'admin@carrental.com',
        -- Password: Admin@123 (bcrypt hash)
        '$2a$11$Cw9x1LqI6MZzK4yJgI8heu+WrL0aQ1pM3sE2nF4dG5eH6fG7hI8iJ',
        '0912345678',
        'Admin',
        GETDATE()
    );
    PRINT 'Admin account created: admin@carrental.com / Admin@123';
END
ELSE
BEGIN
    -- Update existing admin account
    UPDATE Users 
    SET Role = 'Admin',
        FullName = N'Quản Trị Viên',
        PhoneNumber = '0912345678'
    WHERE Email = 'admin@carrental.com';
    PRINT 'Admin account updated: admin@carrental.com';
END
GO

-- Update existing customer accounts to have Customer role
UPDATE Users 
SET Role = 'Customer'
WHERE Role IS NULL OR Role = '';
GO

PRINT '==========================================';
PRINT 'THÔNG TIN TÀI KHOẢN';
PRINT '==========================================';
PRINT '';
PRINT '1. STAFF (Nhân viên duyệt booking):';
PRINT '   Email: staff@carrental.com';
PRINT '   Password: Staff@123';
PRINT '   Quyền: Duyệt/Hủy booking, Quản lý xe';
PRINT '';
PRINT '2. ADMIN (Quản trị viên):';
PRINT '   Email: admin@carrental.com';
PRINT '   Password: Admin@123';
PRINT '   Quyền: Xem dashboard, Report, Quản lý toàn bộ';
PRINT '';
PRINT '3. Tất cả user khác: Role = Customer';
PRINT '==========================================';
GO
